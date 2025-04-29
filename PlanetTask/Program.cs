using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Linq; // Required for LINQ methods like Select


// --- Shared Data Structures ---

/// <summary>
/// Represents a point in 3D space using integer coordinates.
/// Uses a record for value equality and immutability.
/// </summary>
public record Point3D(int X, int Y, int Z);

/// <summary>
/// Represents a planet with its name, coordinates, and priority.
/// Properties use init setters for immutability after object creation.
/// </summary>
public class Planet
{
    public string Name { get; init; }
    public Point3D Coordinates { get; init; }
    public int Priority { get; init; } // Lower number means higher priority (visit sooner)

    public Planet(string name, Point3D coordinates, int priority)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Planet name cannot be empty.", nameof(name));
        // Priorities for actual planets MUST be positive.
        if (priority <= 0)
            throw new ArgumentException("Planet priority must be a positive integer.", nameof(priority));

        Name = name;
        Coordinates = coordinates;
        Priority = priority;
    }

    public override string ToString() => $"{Name} ({Coordinates.X},{Coordinates.Y},{Coordinates.Z}) P:{Priority}";
}

// --- Shared Utilities & Constants ---
public static class SGGWUtils
{
    public static readonly Point3D DeathStarCoords = new Point3D(0, 0, 0);
    public const string DeathStarName = "Death Star";
    public const int FuelLimit = 550; // Maximum distance per segment (Death Star -> ... -> Death Star)

    /// <summary>
    /// Calculates the Manhattan (L1) distance between two points.
    /// This corresponds to the ship's movement constraints (only along axes).
    /// </summary>
    /// <param name="p1">First point.</param>
    /// <param name="p2">Second point.</param>
    /// <returns>The calculated distance as a long.</returns>
    public static long CalculateDistance(Point3D p1, Point3D p2)
    {
        // Using long to prevent potential overflow, although unlikely with typical coordinates.
        return (long)Math.Abs(p1.X - p2.X) + (long)Math.Abs(p1.Y - p2.Y) + (long)Math.Abs(p1.Z - p2.Z);
    }

    /// <summary>
    /// Parses the planet data from a multiline string.
    /// Expected format per line: "name,x,y,z,priority".
    /// Skips lines with parsing errors or invalid data according to Planet constructor rules.
    /// </summary>
    /// <param name="data">String containing the planet data.</param>
    /// <returns>A list of valid Planet objects.</returns>
    public static List<Planet> ParsePlanets(string data)
    {
        List<Planet> planets = new List<Planet>();
        string[] lines = data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        HashSet<string> parsedNames = new HashSet<string>(); // To detect duplicate names in input

        int lineNumber = 0;
        foreach (string line in lines)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) continue; // Skip empty lines

            string[] parts = line.Split(',');
            if (parts.Length == 5)
            {
                try
                {
                    string name = parts[0].Trim();

                    // Check for duplicate names in the input data
                    if (!parsedNames.Add(name))
                    {
                        Console.WriteLine($"[Parser Warning] Line {lineNumber}: Duplicate planet name '{name}' found in input data. Skipping this entry.");
                        continue;
                    }

                    // Use TryParse for robustness against invalid number formats
                    if (!int.TryParse(parts[1].Trim(), out int x) ||
                        !int.TryParse(parts[2].Trim(), out int y) ||
                        !int.TryParse(parts[3].Trim(), out int z) ||
                        !int.TryParse(parts[4].Trim(), out int priority))
                    {
                        Console.WriteLine($"[Parser Warning] Line {lineNumber}: Invalid number format in '{line}'. Skipping.");
                        parsedNames.Remove(name); // Remove name since parsing failed
                        continue;
                    }

                    // Use the Planet constructor which includes validation (e.g., priority > 0)
                    planets.Add(new Planet(name, new Point3D(x, y, z), priority));
                }
                catch (ArgumentException ex) // Catch validation errors from Planet constructor
                {
                    Console.WriteLine($"[Parser Warning] Line {lineNumber}: Invalid data in '{line}' - {ex.Message}. Skipping.");
                    // Attempt to remove name if it was added before the exception
                    parsedNames.Remove(parts[0].Trim());
                }
                catch (FormatException ex) // Less likely with TryParse, but for safety
                {
                    Console.WriteLine($"[Parser Error] Line {lineNumber}: Unexpected format issue in '{line}' - {ex.Message}. Skipping.");
                    parsedNames.Remove(parts[0].Trim());
                }
            }
            else
            {
                Console.WriteLine($"[Parser Warning] Line {lineNumber}: Invalid number of fields in '{line}'. Expected 5, found {parts.Length}. Skipping.");
            }
        }
        return planets;
    }
}

// --- Naive Path Solver ---

/// <summary>
/// Implements a naive strategy to find *a* valid path.
/// It processes planets strictly by priority order (and name as tie-breaker).
/// It returns to the Death Star whenever the *next* planned step plus a
/// hypothetical direct return trip would exceed the fuel limit.
/// This does NOT guarantee the shortest overall path.
/// </summary>
public class SGGWSolver
{
    private readonly List<Planet> _planetsToVisitSorted;

    public SGGWSolver(List<Planet> planets)
    {
        // Sort planets primarily by priority, then by name for a deterministic naive order.
        _planetsToVisitSorted = planets
            .OrderBy(p => p.Priority)
            .ThenBy(p => p.Name) // Simple tie-breaker, not distance-based
            .ToList();
    }

    /// <summary>
    /// Finds a path according to the naive strategy.
    /// </summary>
    /// <returns>A tuple containing the path string and the calculated total distance.
    /// Returns ("Error: ...", -1) if a required step is impossible.</returns>
    public (string Path, long TotalDistance) FindNaivePath()
    {
        List<string> pathNodes = new List<string> { SGGWUtils.DeathStarName }; // Start at Death Star
        long totalDistance = 0;
        Point3D currentLocation = SGGWUtils.DeathStarCoords;
        long currentFuelUsedInSegment = 0; // Use long for consistency with distance
        List<Planet> remainingPlanets = new List<Planet>(_planetsToVisitSorted);
        // Stores names of planets visited within the current segment (between Death Star visits)
        List<string> currentSegmentVisitedPlanets = new List<string>();

        while (remainingPlanets.Count > 0)
        {
            // Always consider the next planet in the pre-sorted list
            Planet nextPlanetToVisit = remainingPlanets[0];

            long distanceToNext = SGGWUtils.CalculateDistance(currentLocation, nextPlanetToVisit.Coordinates);
            // Calculate distance needed for a hypothetical direct return *from* the next planet
            long distanceNextToDeathStar = SGGWUtils.CalculateDistance(nextPlanetToVisit.Coordinates, SGGWUtils.DeathStarCoords);

            // --- Naive Fuel Check ---
            // Can we make the trip TO the next planet, AND still have enough fuel
            // remaining to make it back to the Death Star FROM that next planet?
            // This prevents getting stranded but isn't optimal route planning.
            if (currentFuelUsedInSegment + distanceToNext + distanceNextToDeathStar <= SGGWUtils.FuelLimit)
            {
                // Sufficient fuel for this step + potential return
                currentFuelUsedInSegment += distanceToNext;
                totalDistance += distanceToNext;
                currentLocation = nextPlanetToVisit.Coordinates;
                currentSegmentVisitedPlanets.Add(nextPlanetToVisit.Name);
                remainingPlanets.RemoveAt(0); // Planet successfully visited in this segment
            }
            else
            {
                // Not enough fuel for the next step + guaranteed return.
                // Must return to Death Star now.

                // Check if we are stuck: If we haven't visited any planet in this segment yet,
                // and even the direct trip to the *next* planet and back exceeds the limit,
                // then the route is impossible with the current constraints.
                if (currentSegmentVisitedPlanets.Count == 0 && (distanceToNext + distanceNextToDeathStar > SGGWUtils.FuelLimit))
                {
                    Console.WriteLine($"[Solver Error] Impossible step: Cannot travel from current location {currentLocation} to {nextPlanetToVisit.Name} (Dist: {distanceToNext}) and guarantee return (Return Dist: {distanceNextToDeathStar}) within fuel limit {SGGWUtils.FuelLimit}. Aborting.");
                    return ("Error: Impossible Route", -1);
                }

                // Calculate distance back to base from the *current* location
                long distanceBackToBase = SGGWUtils.CalculateDistance(currentLocation, SGGWUtils.DeathStarCoords);

                // Check if the return trip itself exceeds fuel (should only happen if FuelLimit is extremely small or current location is very far)
                if (currentFuelUsedInSegment + distanceBackToBase > SGGWUtils.FuelLimit)
                {
                    // This implies we could reach the current location, but cannot return from it within the segment limit.
                    Console.WriteLine($"[Solver Error] Impossible return: Cannot travel back to Death Star from {currentLocation} (Dist: {distanceBackToBase}) within remaining fuel for segment (Used: {currentFuelUsedInSegment}, Limit: {SGGWUtils.FuelLimit}). Aborting.");
                    return ("Error: Impossible Return Trip", -1);
                }

                totalDistance += distanceBackToBase;

                // Add planets from the completed segment to the main path
                pathNodes.AddRange(currentSegmentVisitedPlanets);
                currentSegmentVisitedPlanets.Clear(); // Reset for the new segment

                pathNodes.Add(SGGWUtils.DeathStarName); // Add refueling stop

                // Reset state for the new segment starting from Death Star
                currentLocation = SGGWUtils.DeathStarCoords;
                currentFuelUsedInSegment = 0;

                // The 'nextPlanetToVisit' was NOT visited in the previous segment
                // and remains at the head of 'remainingPlanets' to be considered first
                // in this new segment.
            }
        }

        // After the loop, add any planets visited in the final segment
        pathNodes.AddRange(currentSegmentVisitedPlanets);

        // Final return trip to Death Star from the last visited location
        if (currentLocation != SGGWUtils.DeathStarCoords) // Avoid adding 0 distance if already at base
        {
            long finalDistanceToBase = SGGWUtils.CalculateDistance(currentLocation, SGGWUtils.DeathStarCoords);

            // Check fuel for the final return trip
            if (currentFuelUsedInSegment + finalDistanceToBase > SGGWUtils.FuelLimit)
            {
                Console.WriteLine($"[Solver Error] Impossible final return: Cannot travel back to Death Star from {currentLocation} (Dist: {finalDistanceToBase}) within remaining fuel for last segment (Used: {currentFuelUsedInSegment}, Limit: {SGGWUtils.FuelLimit}). Aborting.");
                return ("Error: Impossible Final Return", -1);
            }
            totalDistance += finalDistanceToBase;
        }

        // Ensure the path always ends at the Death Star, even if the last action was arriving there.
        if (pathNodes.LastOrDefault() != SGGWUtils.DeathStarName)
        {
            pathNodes.Add(SGGWUtils.DeathStarName);
        }

        return (string.Join(",", pathNodes), totalDistance);
    }
}

// --- Path Validation Checker ---

/// <summary>
/// Validates a given path string against the rules of the SGGW problem.
/// Checks for: Start/End points, known locations, fuel limits per segment,
/// duplicate visits, priority order violations, and complete coverage of all required planets.
/// </summary>
public class SGGWChecker
{
    private readonly List<Planet> _allPlanetsDefinition;
    // NOTE: This lookup ONLY contains the actual planets to be visited, NOT the Death Star.
    private readonly Dictionary<string, Planet> _planetLookup;
    private readonly HashSet<string> _requiredPlanetNames; // Names of planets that *must* be visited

    public SGGWChecker(List<Planet> allPlanets)
    {
        _allPlanetsDefinition = allPlanets ?? throw new ArgumentNullException(nameof(allPlanets));

        // Create a lookup dictionary for efficient access by name for actual planets.
        // Handle potential duplicate names passed in the list (though parser should prevent this).
        try
        {
            _planetLookup = _allPlanetsDefinition.ToDictionary(p => p.Name, p => p);
        }
        catch (ArgumentException ex)
        {
            // This indicates duplicate planet names in the input list provided to the checker.
            throw new ArgumentException("Duplicate planet names found in the input planet list provided to the checker. Check the parsing stage.", ex);
        }

        // Store the set of names that must appear in the path (excluding Death Star).
        _requiredPlanetNames = _allPlanetsDefinition.Select(p => p.Name).ToHashSet();

        // DO NOT add Death Star to _planetLookup using Planet constructor, as it violates priority rule.
        // Handle Death Star explicitly in CheckPath.
    }

    /// <summary>
    /// Checks if the provided path string is valid according to the rules.
    /// </summary>
    /// <param name="pathString">The comma-separated path string (e.g., "Death Star,Tatooine,Death Star,...").</param>
    /// <returns>A tuple: (bool IsValid, long TotalDistance, string Message).
    /// TotalDistance is -1 if IsValid is false.</returns>
    public (bool IsValid, long TotalDistance, string Message) CheckPath(string pathString)
    {
        if (string.IsNullOrWhiteSpace(pathString))
            return (false, -1, "Validation Error: Path string is empty or whitespace.");

        string[] pathNodes = pathString.Split(',');

        // Basic structural checks
        if (pathNodes.Length < 2) // Need at least "Start, End"
            return (false, -1, "Validation Error: Path must contain at least a start and end point.");
        if (pathNodes[0] != SGGWUtils.DeathStarName)
            return (false, -1, $"Validation Error: Path must start with '{SGGWUtils.DeathStarName}'. Found: '{pathNodes[0]}'.");
        if (pathNodes[^1] != SGGWUtils.DeathStarName) // pathNodes[^1] is C# 8.0+ syntax for the last element
            return (false, -1, $"Validation Error: Path must end with '{SGGWUtils.DeathStarName}'. Found: '{pathNodes[^1]}'.");

        long totalDistance = 0;
        long currentSegmentFuel = 0; // Fuel used since last Death Star visit
        HashSet<string> visitedPlanetsInPath = new HashSet<string>(); // Tracks unique planets visited
        int maxPriorityVisitedInPath = 0; // Track highest priority encountered *anywhere* in the path so far

        // Iterate through the path segments (from node 0 to 1, 1 to 2, etc.)
        for (int i = 1; i < pathNodes.Length; i++)
        {
            string previousNodeName = pathNodes[i - 1];
            string currentNodeName = pathNodes[i];

            Point3D previousLocation;
            Point3D currentTargetLocation;
            Planet? currentPlanet = null; // Represents the planet object if currentNodeName is a planet

            // --- Determine Coordinates and Planet Object ---

            // Previous Location Coordinates
            if (previousNodeName == SGGWUtils.DeathStarName)
            {
                previousLocation = SGGWUtils.DeathStarCoords;
            }
            else if (_planetLookup.TryGetValue(previousNodeName, out Planet prevPlanet))
            {
                previousLocation = prevPlanet.Coordinates;
            }
            else // Previous node name is not Death Star and not in planet lookup
            {
                return (false, -1, $"Validation Error: Unknown previous location '{previousNodeName}' at step {i - 1}.");
            }

            // Current Location Coordinates and Planet Object (if applicable)
            if (currentNodeName == SGGWUtils.DeathStarName)
            {
                currentTargetLocation = SGGWUtils.DeathStarCoords;
                currentPlanet = null; // It's the Death Star, not a planet to visit
            }
            else if (_planetLookup.TryGetValue(currentNodeName, out currentPlanet)) // Assigns to currentPlanet if found
            {
                currentTargetLocation = currentPlanet.Coordinates;
            }
            else // Current node name is not Death Star and not in planet lookup
            {
                return (false, -1, $"Validation Error: Unknown current location '{currentNodeName}' at step {i}.");
            }

            // --- Calculate Distance and Check Fuel ---
            long distanceStep = SGGWUtils.CalculateDistance(previousLocation, currentTargetLocation);
            totalDistance += distanceStep;
            currentSegmentFuel += distanceStep;

            // Check fuel limit violation for the current segment *after* adding the step distance
            if (currentSegmentFuel > SGGWUtils.FuelLimit)
                return (false, -1, $"Validation Error: Fuel limit ({SGGWUtils.FuelLimit}) exceeded in segment ending at '{currentNodeName}' (Step {i}). Fuel used in segment: {currentSegmentFuel}.");

            // --- Apply Rules Based on Current Node ---

            if (currentPlanet != null) // It's a regular planet visit (currentPlanet is not null)
            {
                // Check for revisiting a planet (not allowed)
                if (!visitedPlanetsInPath.Add(currentNodeName)) // .Add returns false if item already exists
                {
                    return (false, -1, $"Validation Error: Planet '{currentNodeName}' visited more than once (at Step {i}).");
                }
                // Note: visitedPlanetsInPath now contains currentNodeName

                // --- Priority Check ---
                // Ensures that we never visit a planet with a lower priority number
                // after having already visited *any* planet with a higher priority number
                // anywhere earlier in the path.
                if (currentPlanet.Priority < maxPriorityVisitedInPath)
                {
                    return (false, -1, $"Validation Error: Priority violation at Step {i}. Visited '{currentNodeName}' (Priority {currentPlanet.Priority}) after a planet with higher priority ({maxPriorityVisitedInPath}) was already visited earlier in the path.");
                }
                // Update the maximum priority seen so far in the entire path traversal
                maxPriorityVisitedInPath = Math.Max(maxPriorityVisitedInPath, currentPlanet.Priority);
            }
            else // Current node IS Death Star (refueling stop or the final end)
            {
                // Reset fuel counter for the next segment that starts from here
                currentSegmentFuel = 0;
            }
        } // End of path traversal loop

        // --- Final Validation Checks ---

        // 1. Check if the number of unique planets visited matches the required number
        if (visitedPlanetsInPath.Count != _requiredPlanetNames.Count)
        {
            // Using '!' (null-forgiving operator) as Except() followed by string.Join()
            // is highly unlikely to be null in this context, satisfying the compiler.
            string missing = string.Join(", ", _requiredPlanetNames.Except(visitedPlanetsInPath)!);
            string extra = string.Join(", ", visitedPlanetsInPath.Except(_requiredPlanetNames)!);
            string message = $"Validation Error: Incorrect number of unique planets visited. Expected: {_requiredPlanetNames.Count}, Found: {visitedPlanetsInPath.Count}.";
            if (!string.IsNullOrEmpty(missing)) message += $" Missing: [{missing}].";
            // The 'extra' check is mostly redundant if the duplicate check works, but good for completeness.
            if (!string.IsNullOrEmpty(extra)) message += $" Extra/Incorrect: [{extra}].";
            return (false, -1, message);
        }

        // 2. More robust check: Ensure the set of visited planets is exactly the set required
        if (!_requiredPlanetNames.SetEquals(visitedPlanetsInPath))
        {
            // This provides more detail if the count check somehow passed incorrectly
            string missing = string.Join(", ", _requiredPlanetNames.Except(visitedPlanetsInPath)!);
            string extra = string.Join(", ", visitedPlanetsInPath.Except(_requiredPlanetNames)!);
            return (false, -1, $"Validation Error: Did not visit the exact set of required planets. Missing: [{missing}]. Extra/Incorrect: [{extra}].");
        }

        // If all checks passed
        return (true, totalDistance, "Path is valid.");
    }
}

// --- Main Program Execution ---
public class Program
{
    // Hardcoded input data as requested
    private const string PlanetData = @"Coruscant,12,34,56,1
Naboo,23,45,67,3
Tatooine,34,56,78,2
Kashyyyk,45,67,89,1
Mustafar,56,78,90,4
Hoth,67,89,12,2
Dagobah,78,90,23,3
Endor,90,12,34,1
Kamino,10,20,30,5
Geonosis,20,30,40,2
Alderaan,30,40,50,4
Bespin,40,50,60,1
Yavin4,50,60,70,3
Felucia,60,70,80,2
Mandalore,70,80,90,1
Utapau,80,90,10,4
Ryloth,90,10,20,2
Jakku,11,22,33,3
Scarif,22,33,44,1
Lothal,33,44,55,5
Malachor,15,40,50,1
Dathomir,67,23,45,3
Exegol,78,34,56,2
Corellia,50,70,85,1
Onderon,90,56,78,4
Ilum,12,67,89,2
Saleucami,80,85,25,3
Mygeeto,85,15,40,1
Christophsis,30,10,20,5
Serenno,25,35,45,2
Zygerria,50,30,40,4
Umbara,44,55,66,1
Kessel,70,50,60,3
Savareen,65,75,85,2
Mimban,75,85,88,1
Vandor,10,80,90,4
Jedha,20,90,10,2
Eadu,13,24,35,3
Wobani,44,22,33,1
Lahmu,55,33,44,5";

    public static void Main(string[] args)
    {
        Console.WriteLine("--- SGGW Mission Planner ---");
        Console.WriteLine($"Fuel Limit Per Segment: {SGGWUtils.FuelLimit}");
        Console.WriteLine("Parsing planet data...");

        List<Planet> planets = SGGWUtils.ParsePlanets(PlanetData);
        if (planets == null || planets.Count == 0) // Check if parsing failed or returned empty
        {
            Console.WriteLine("Error: No valid planet data could be parsed. Exiting.");
            return;
        }
        Console.WriteLine($"Parsed {planets.Count} planets successfully.");
        Console.WriteLine("----------------------------------------");

        Console.WriteLine("Running Naive Solver...");
        SGGWSolver solver = new SGGWSolver(planets);
        (string generatedPath, long solverDistance) = solver.FindNaivePath();

        if (solverDistance == -1) // Check for solver error condition
        {
            Console.WriteLine("Solver encountered an error and could not generate a valid path.");
            Console.WriteLine($"Solver Message: {generatedPath}"); // Path string contains the error message here
            return;
        }

        Console.WriteLine("Solver Finished.");
        // Calculate steps correctly: number of segments between nodes
        int steps = generatedPath.Split(',').Length - 1;
        Console.WriteLine($"Generated Path ({steps} steps):");
        Console.WriteLine(generatedPath);
        Console.WriteLine($"Solver Calculated Total Distance: {solverDistance}");
        Console.WriteLine("----------------------------------------");


        Console.WriteLine("Running Checker on Generated Path...");
        SGGWChecker checker;
        try
        {
            checker = new SGGWChecker(planets);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error initializing Checker: {ex.Message}");
            return;
        }

        (bool isValid, long checkerDistance, string message) = checker.CheckPath(generatedPath);

        Console.WriteLine("Checker Finished.");
        Console.WriteLine($"Is Path Valid? : {isValid}");
        Console.WriteLine($"Checker Message: {message}");
        if (isValid)
        {
            Console.WriteLine($"Checker Calculated Total Distance: {checkerDistance}");
            // Sanity check: The solver's distance and checker's distance for the *same path* should match.
            if (checkerDistance != solverDistance)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[CRITICAL WARNING] Solver distance ({solverDistance}) and Checker distance ({checkerDistance}) for the generated path DO NOT MATCH! There might be a bug in distance calculation in either the Solver or the Checker.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[Sanity Check Passed] Solver and Checker distances match.");
                Console.ResetColor();
            }
        }
        Console.WriteLine("----------------------------------------");

        Console.WriteLine("Execution Complete.");
    }
}


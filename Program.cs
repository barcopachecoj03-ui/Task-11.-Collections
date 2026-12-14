using CollectionsApp.Models;

// 1. Create a dictionary
Dictionary<int, Student> studentsById = new();

// 2. Add students
studentsById.Add(
    401,
    new Student(401, "Ana Lopez", 20, "Computer Science"));

studentsById.Add(
    402,
    new Student(402, "Luis Perez", 22, "Mathematics"));

bool wasAdded = studentsById.TryAdd(
    402,
    new Student(402, "Different Student", 22, "Mathematics"));

Console.WriteLine($"Added duplicate ID: {wasAdded}");

studentsById[403] = new Student(403, "Sara Kim", 21, "Physics");

// 3. Read students
Student ana = studentsById[401];
Console.WriteLine(ana);

if (studentsById.TryGetValue(402, out Student? luis))
{
    Console.WriteLine($"Found: {luis}");
}
else
{
    Console.WriteLine("Student 402 was not found.");
}

// 4. Check keys and values
Console.WriteLine(
    $"Contains student 401: {studentsById.ContainsKey(401)}");

Console.WriteLine(
    $"Contains Ana: {studentsById.ContainsValue(ana)}");

foreach (int studentId in studentsById.Keys)
{
    Console.WriteLine($"Key: {studentId}");
}

foreach (Student student in studentsById.Values)
{
    Console.WriteLine($"Value: {student}");
}

// 5. Iterate through key-value pairs
foreach (KeyValuePair<int, Student> entry in studentsById)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}

// 6. Update and remove items
studentsById[403] =
    new Student(403, "Sara Kim", 22, "Data Science");

bool wasRemoved = studentsById.Remove(402);
Console.WriteLine($"Student 402 removed: {wasRemoved}");

studentsById.Clear();
Console.WriteLine($"Dictionary count: {studentsById.Count}");

// --- YOUR TURN (EXERCISES) ---
Console.WriteLine("\n--- YOUR TURN (Dictionary) ---");
// 1. Add three students with unique IDs
studentsById.Add(501, new Student(501, "Elena Gomez", 20, "Architecture"));
studentsById.Add(502, new Student(502, "Carlos Ruiz", 23, "Economics"));
studentsById.Add(503, new Student(503, "Sofia Castro", 21, "Chemistry"));

// 2. Try to add a duplicate ID with TryAdd()
bool duplicateAdded = studentsById.TryAdd(501, new Student(501, "Fake Student", 99, "None"));
Console.WriteLine($"Duplicate ID 501 added: {duplicateAdded}");

// 3. Update one student with the indexer
studentsById[502] = new Student(502, "Carlos Ruiz", 24, "Finance");
Console.WriteLine($"Updated student 502: {studentsById[502]}");

// 4. Search for a missing ID with TryGetValue()
if (studentsById.TryGetValue(999, out Student? missingStudent))
{
    Console.WriteLine($"Found: {missingStudent}");
}
else
{
    Console.WriteLine("Student 999 was not found.");
}

// 5. Remove one student with Remove()
bool removed503 = studentsById.Remove(503);
Console.WriteLine($"Student 503 removed: {removed503}. Total remaining: {studentsById.Count}");
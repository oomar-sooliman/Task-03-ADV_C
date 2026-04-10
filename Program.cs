using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment03_Collections
{
    class Program
    {
        static void Main(string[] args)
        {
            Exercise1_StudentGradeManager();
            Exercise2_Leaderboard();
            Exercise3_PhoneBook();
            Exercise4_UniqueEmailValidator();
            Exercise5_PrintQueueSimulator();
            Exercise6_BrowserHistory();
        }

        // =============================================================
        // Exercise 1: Student Grade Manager
        // Collection used: List<int>
        // Why: List preserves insertion order, allows duplicates,
        //      supports Sort(), Find(), FindAll(), RemoveAll(), Select()
        // =============================================================
        static void Exercise1_StudentGradeManager()
        {
            Console.WriteLine("========== Exercise 1: Student Grade Manager ==========\n");

            // Step 1: Create the List
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // Step 2: Print collection, Count, first and last grade
            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine("Count: "  + grades.Count);
            Console.WriteLine("First: "  + grades[0]);
            Console.WriteLine("Last:  "  + grades[grades.Count - 1]);

            // Step 3: Sort ascending then print
            grades.Sort();
            Console.WriteLine("\nSorted Grades: " + string.Join(", ", grades));

            // Step 4: Get first grade above 90
            int firstAbove90 = grades.Find(g => g > 90);
            Console.WriteLine("\nFirst grade above 90: " + firstAbove90);

            // Step 5: Get all grades below 75 (failing grades)
            List<int> failing = grades.FindAll(g => g < 75);
            Console.WriteLine("Failing grades (below 75): " + string.Join(", ", failing));

            // Step 6: Remove all failing grades (below 75)
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("After removing failing grades: " + string.Join(", ", grades));

            // Step 7: Check if any grade equals 100
            bool hasHundred = grades.Contains(100);
            Console.WriteLine("Any grade equals 100? " + hasHundred);

            // Step 8: Create List<string> where each grade becomes "Grade: X"
            List<string> gradeLabels = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine("Grade Labels: " + string.Join(", ", gradeLabels));

            Console.WriteLine();
        }

        // =============================================================
        // Exercise 2: Leaderboard
        // Collection used: SortedDictionary<int, string>
        // Why: SortedDictionary automatically keeps keys (scores) sorted
        //      in ascending order — perfect for a leaderboard ranking.
        // =============================================================
        static void Exercise2_Leaderboard()
        {
            Console.WriteLine("========== Exercise 2: Leaderboard ==========\n");

            // Step 1: Add players (auto-sorted by score key)
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            // Step 2: Print all entries (already sorted by score)
            Console.WriteLine("Leaderboard (sorted by score):");
            foreach (KeyValuePair<int, string> entry in leaderboard)
                Console.WriteLine($"  Score: {entry.Key} → {entry.Value}");

            // Step 3: Access first key and first value
            int    firstKey   = leaderboard.Keys.Min();
            string firstValue = leaderboard[firstKey];
            Console.WriteLine($"\nFirst Key (lowest score): {firstKey}");
            Console.WriteLine($"First Value: {firstValue}");

            // Step 4: Check if score 500 exists
            bool score500Exists = leaderboard.ContainsKey(500);
            Console.WriteLine($"\nScore 500 exists? {score500Exists}");

            // Step 5: Safely get player with score 999 (doesn't exist)
            bool found999 = leaderboard.TryGetValue(999, out string player999);
            Console.WriteLine($"Player with score 999: {(found999 ? player999 : "Not Found")}");

            // Step 6: Remove player with score 200 and print updated list
            leaderboard.Remove(200);
            Console.WriteLine("\nUpdated Leaderboard (after removing score 200):");
            foreach (KeyValuePair<int, string> entry in leaderboard)
                Console.WriteLine($"  Score: {entry.Key} → {entry.Value}");

            Console.WriteLine();
        }

        // =============================================================
        // Exercise 3: Phone Book
        // Collection used: Dictionary<string, string>
        // Why: Dictionary gives O(1) lookup by name (key → phone number),
        //      and supports Add(), TryAdd(), TryGetValue(), [] syntax.
        // =============================================================
        static void Exercise3_PhoneBook()
        {
            Console.WriteLine("========== Exercise 3: Phone Book ==========\n");

            // Step 1: Create phone book with 4 contacts
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "010-1111-2222" },
                { "Sara",  "010-3333-4444" },
                { "Ali",   "010-5555-6666" },
                { "Mona",  "010-7777-8888" }
            };
            Console.WriteLine("Phone book created with 4 contacts.");

            // Step 2: Add a new contact using [] syntax (adds or updates)
            phoneBook["Omar"] = "010-9999-0000";
            Console.WriteLine("Added Omar using [] syntax.");

            // Step 3: Try adding a duplicate using .Add() → catch exception
            try
            {
                phoneBook.Add("Ahmed", "010-0000-1111");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[Exception caught] .Add() failed: {ex.Message}");
            }

            // Step 4: Try adding a duplicate using .TryAdd()
            bool tryAddResult = phoneBook.TryAdd("Sara", "010-0000-9999");
            Console.WriteLine($".TryAdd() for duplicate 'Sara' succeeded? {tryAddResult}");

            // Step 5: Search for a contact that doesn't exist
            bool exists = phoneBook.ContainsKey("Khaled");
            Console.WriteLine($"\nSearch for 'Khaled': {(exists ? "Found" : "Not Found")}");

            // Step 6: Get a contact with a fallback of "Not Found"
            phoneBook.TryGetValue("Khaled", out string khaled);
            Console.WriteLine($"Khaled's number: {khaled ?? "Not Found"}");

            // Step 7: Print all Keys on one line, then all Values on another
            Console.WriteLine("\nAll Names:   " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("All Numbers: " + string.Join(", ", phoneBook.Values));

            Console.WriteLine();
        }

        // =============================================================
        // Exercise 4: Unique Email Validator
        // Collection used: HashSet<string>
        // Why: HashSet stores only unique values and supports fast O(1)
        //      lookups. With OrdinalIgnoreCase it treats "A@b.com" and
        //      "a@b.com" as the same email — perfect for deduplication.
        // =============================================================
        static void Exercise4_UniqueEmailValidator()
        {
            Console.WriteLine("========== Exercise 4: Unique Email Validator ==========\n");

            // Step 1 + 2: Create case-insensitive HashSet and add emails
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");   // duplicate of above (case-insensitive)
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");    // duplicate of above (case-insensitive)

            // Step 3: Print Count and explain why
            Console.WriteLine($"Count: {emails.Count}");
            Console.WriteLine("Explanation: Only 2 are stored ('ahmed@test.com' and 'sara@test.com').");
            Console.WriteLine("HashSet with OrdinalIgnoreCase treats uppercase and lowercase");
            Console.WriteLine("as identical, so duplicates are ignored automatically.");
            Console.WriteLine("Stored emails: " + string.Join(", ", emails));

            // Step 4: Create Set A and Set B
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };
            Console.WriteLine($"\nSet A: {{{string.Join(", ", setA)}}}");
            Console.WriteLine($"Set B: {{{string.Join(", ", setB)}}}");

            // Step 5a: UnionWith (A ∪ B) — need copies since operations modify in place
            HashSet<int> unionSet = new HashSet<int>(setA);
            unionSet.UnionWith(setB);
            Console.WriteLine($"\nUnion (A ∪ B):     {{{string.Join(", ", unionSet)}}}");

            // Step 5b: IntersectWith (A ∩ B)
            HashSet<int> intersectSet = new HashSet<int>(setA);
            intersectSet.IntersectWith(setB);
            Console.WriteLine($"Intersect (A ∩ B): {{{string.Join(", ", intersectSet)}}}");

            // Step 5c: ExceptWith (A - B)
            HashSet<int> exceptSet = new HashSet<int>(setA);
            exceptSet.ExceptWith(setB);
            Console.WriteLine($"Except (A - B):    {{{string.Join(", ", exceptSet)}}}");

            // Step 6: IsSubsetOf — check if {1,2} is a subset of Set A
            HashSet<int> subset = new HashSet<int> { 1, 2 };
            bool isSubset = subset.IsSubsetOf(setA);
            Console.WriteLine($"\n{{1,2}} is a subset of Set A? {isSubset}");

            Console.WriteLine();
        }

        // =============================================================
        // Exercise 5: Print Queue Simulator
        // Collection used: Queue<string>
        // Why: Queue follows FIFO (First In, First Out) — exactly how
        //      a real printer queue works: first document added = first printed.
        // =============================================================
        static void Exercise5_PrintQueueSimulator()
        {
            Console.WriteLine("========== Exercise 5: Print Queue Simulator ==========\n");

            // Create and fill the queue
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            // Step 1: Print queue contents and Count
            Console.WriteLine("Print Queue: " + string.Join(", ", printQueue));
            Console.WriteLine("Count: " + printQueue.Count);

            // Step 2: Peek — see next without removing
            Console.WriteLine($"\nNext to print (Peek): {printQueue.Peek()}");
            Console.WriteLine("Count after Peek: " + printQueue.Count + " (unchanged)");

            // Step 3: Dequeue each document
            Console.WriteLine("\nProcessing queue:");
            while (printQueue.Count > 0)
            {
                string doc = printQueue.Dequeue();
                Console.WriteLine($"  Printing: {doc}");
            }

            // Step 4: TryDequeue on empty queue
            bool dequeued = printQueue.TryDequeue(out string result);
            Console.WriteLine($"\nTryDequeue on empty queue → success: {dequeued}, value: '{result ?? "null"}'");
            Console.WriteLine("TryDequeue returns false safely — no exception thrown.");

            Console.WriteLine();
        }

        // =============================================================
        // Exercise 6: Browser History (Undo)
        // Collection used: Stack<string>
        // Why: Stack follows LIFO (Last In, First Out) — the most
        //      recently visited page is on top, exactly like a browser's
        //      back button. Pop removes the current page to go back.
        // =============================================================
        static void Exercise6_BrowserHistory()
        {
            Console.WriteLine("========== Exercise 6: Browser History (Undo) ==========\n");

            // Step 1: Push 5 URLs
            Stack<string> history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine("Browser history (top = current page):");
            foreach (string url in history)
                Console.WriteLine("  " + url);

            // Step 2: Peek — see current page without removing
            Console.WriteLine($"\nCurrent page (Peek): {history.Peek()}");

            // Step 3: Press "back" 3 times using Pop
            Console.WriteLine("\nPressing back 3 times:");
            for (int i = 0; i < 3; i++)
            {
                string left = history.Pop();
                Console.WriteLine($"  Left: {left}");
            }

            // Step 4: Print current page after going back
            Console.WriteLine($"\nCurrent page after going back: {history.Peek()}");

            // Step 5: Empty the stack then try TryPop
            history.Pop(); // remove remaining pages
            history.Pop();
            bool popped = history.TryPop(out string poppedUrl);
            Console.WriteLine($"\nTryPop on empty stack → success: {popped}, value: '{poppedUrl ?? "null"}'");
            Console.WriteLine("TryPop returns false safely — no exception thrown.");

            Console.WriteLine();
        }
    }
}

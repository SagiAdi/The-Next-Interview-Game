using System.Collections.Generic;

// One programming question as it is written in the bank: the right answer and three wrong ones.
public readonly struct PuzzleTemplate
{
    public PuzzleTemplate(string language, int difficulty, string prompt, string code,
                          string correct, string wrong1, string wrong2, string wrong3)
    {
        Language = language;
        Difficulty = difficulty;
        Prompt = prompt;
        Code = code;
        Correct = correct;
        Wrong = new[] { wrong1, wrong2, wrong3 };
    }

    public string Language { get; }

    public int Difficulty { get; }

    public string Prompt { get; }

    public string Code { get; }

    public string Correct { get; }

    public string[] Wrong { get; }
}

// All the questions of the game: 36 questions about Python and Java, 12 for each difficulty.
// Easy = basic syntax, medium = common library and language rules, hard = tricky behaviour.
// Every "What does this print?" answer was checked by running the code.
public static class PuzzleBank
{
    public const int MinDifficulty = 1;
    public const int MaxDifficulty = 3;

    private static readonly PuzzleTemplate[] Templates =
    {
        new PuzzleTemplate("Python", 1, "What does this print?", "print(2 ** 3)", "8", "6", "9", "23"),
        new PuzzleTemplate("Python", 1, "What does this print?", "print(len(\"hello\"))", "5", "4", "6", "hello"),
        new PuzzleTemplate("Python", 1, "What does this print?", "x = [1, 2, 3]\nprint(x[-1])", "3", "1", "2", "IndexError"),
        new PuzzleTemplate("Python", 1, "What does this print?", "print(\"a\" + \"b\" * 2)", "abb", "abab", "aabb", "ab2"),
        new PuzzleTemplate("Python", 1, "What does this print?", "print(10 // 3)", "3", "3.33", "4", "1"),
        new PuzzleTemplate("Python", 1, "Which keyword defines a function in Python?", "", "def", "func", "function", "fun"),
        new PuzzleTemplate("Java", 1, "Which type holds true or false in Java?", "", "boolean", "bool", "bit", "Bool"),
        new PuzzleTemplate("Java", 1, "What does this print?", "int x = 7 / 2;\nSystem.out.println(x);", "3", "3.5", "4", "3.0"),
        new PuzzleTemplate("Java", 1, "What does this print?", "System.out.println(\"Hi\".length());", "2", "1", "3", "Hi"),
        new PuzzleTemplate("Java", 1, "What is the index of the first element of a Java array?", "", "0", "1", "-1", "it depends on the size"),
        new PuzzleTemplate("Java", 1, "Which method does a Java program start from?", "", "public static void main(String[] args)", "static void start()", "public void run()", "main()"),
        new PuzzleTemplate("Java", 1, "What does this print?", "System.out.println(5 + 3 + \"x\");", "8x", "53x", "5+3x", "x8"),
        new PuzzleTemplate("Python", 2, "What does this print?", "print([1, 2, 3][1:])", "[2, 3]", "[1, 2]", "[1]", "[3]"),
        new PuzzleTemplate("Python", 2, "What does this print?", "d = {\"a\": 1}\nd[\"b\"] = 2\nprint(len(d))", "2", "1", "3", "KeyError"),
        new PuzzleTemplate("Python", 2, "What does this print?", "print(bool(\"False\"))", "True", "False", "\"False\"", "Error"),
        new PuzzleTemplate("Python", 2, "What does this print?", "for i in range(3):\n    print(i, end=\" \")", "0 1 2 ", "1 2 3 ", "0 1 2 3 ", "1 2 "),
        new PuzzleTemplate("Python", 2, "What does this print?", "s = \"python\"\nprint(s[::-1])", "nohtyp", "python", "pyth", "nyhtop"),
        new PuzzleTemplate("Python", 2, "What does this print?", "a = [1, 2]\nb = a\nb.append(3)\nprint(len(a))", "3", "2", "1", "Error"),
        new PuzzleTemplate("Java", 2, "What does this print?", "String a = \"hi\";\nString b = new String(\"hi\");\nSystem.out.println(a == b);", "false", "true", "hi", "compile error"),
        new PuzzleTemplate("Java", 2, "What does this print?", "int[] a = new int[3];\nSystem.out.println(a[0]);", "0", "null", "1", "ArrayIndexOutOfBoundsException"),
        new PuzzleTemplate("Java", 2, "Which collection never holds the same element twice?", "", "HashSet", "ArrayList", "LinkedList", "Stack"),
        new PuzzleTemplate("Java", 2, "What does this print?", "char c = 'a';\nc++;\nSystem.out.println(c);", "b", "98", "a1", "compile error"),
        new PuzzleTemplate("Java", 2, "Which keyword stops a class from being extended?", "", "final", "static", "sealed class only", "abstract"),
        new PuzzleTemplate("Java", 2, "What does this print?", "int i = 5;\nSystem.out.println(i++ + ++i);", "12", "10", "11", "13"),
        new PuzzleTemplate("Python", 3, "What does the last line print?", "def f(x, acc=[]):\n    acc.append(x)\n    return acc\nf(1)\nprint(f(2))", "[1, 2]", "[2]", "[1]", "[2, 1]"),
        new PuzzleTemplate("Python", 3, "What does this print?", "print(0.1 + 0.2 == 0.3)", "False", "True", "0.3", "Error"),
        new PuzzleTemplate("Python", 3, "What does this print?", "print([i * i for i in range(4) if i % 2])", "[1, 9]", "[0, 4]", "[1, 4, 9]", "[1, 3]"),
        new PuzzleTemplate("Python", 3, "What happens when this runs?", "x = (1, 2)\nx[0] = 5", "TypeError", "x becomes (5, 2)", "IndexError", "SyntaxError"),
        new PuzzleTemplate("Python", 3, "What does this print?", "a = [1, 2, 3]\nprint(a is a[:])", "False", "True", "[1, 2, 3]", "Error"),
        new PuzzleTemplate("Python", 3, "What does this print?", "print(list(map(lambda x: x * 2, filter(lambda x: x > 1, [1, 2, 3]))))", "[4, 6]", "[2, 4, 6]", "[2, 3]", "[4, 6, 8]"),
        new PuzzleTemplate("Java", 3, "What does this print?", "Integer a = 1000, b = 1000;\nSystem.out.println(a == b);", "false", "true", "1000", "compile error"),
        new PuzzleTemplate("Java", 3, "What does this print?", "System.out.println('a' + 'b');", "195", "ab", "97b", "compile error"),
        new PuzzleTemplate("Java", 3, "What happens when f() is called?", "static int f() {\n    try { return 1; }\n    finally { System.out.println(\"F\"); }\n}", "It prints F, then returns 1", "It returns 1 and prints nothing", "It prints F and returns nothing", "It does not compile"),
        new PuzzleTemplate("Java", 3, "What does this print?", "String s = null;\nSystem.out.println(s + \"x\");", "nullx", "x", "NullPointerException", "compile error"),
        new PuzzleTemplate("Java", 3, "What is true about a static method in Java?", "", "It cannot use instance fields without an object", "It can only be called on an object", "It cannot take parameters", "It is always public"),
        new PuzzleTemplate("Java", 3, "What does this print?", "List<Integer> l = new ArrayList<>(List.of(1, 2, 3));\nl.remove(1);\nSystem.out.println(l);", "[1, 3]", "[2, 3]", "[1, 2]", "[1, 2, 3]"),
    };

    public static IReadOnlyList<PuzzleTemplate> All => Templates;

    public static List<PuzzleTemplate> Of(int difficulty)
    {
        var list = new List<PuzzleTemplate>();
        foreach (PuzzleTemplate template in Templates)
        {
            if (template.Difficulty == difficulty)
            {
                list.Add(template);
            }
        }

        return list;
    }
}

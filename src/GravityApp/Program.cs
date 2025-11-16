using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;

namespace GravityApp
{
    class Program
    {
        static Dictionary<string, string> variables = new Dictionary<string, string>();
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("Gravity Interpreter v1.1 (fully functional, colored!)");

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("> ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                // Split multiple commands by ;
                string[] commands = input.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (string cmd in commands)
                {
                    string trimmed = cmd.Trim();
                    if (string.IsNullOrEmpty(trimmed)) continue;

                    // Ignore comments starting with #
                    if (trimmed.StartsWith("#")) continue;

                    RunCommand(trimmed);
                }
            }
        }

        static void RunCommand(string input)
        {
            string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string cmd = parts[0].ToLower();
            string arg = parts.Length > 1 ? parts[1].Trim() : "";

            try
            {
                switch (cmd)
                {
                    // ------------------- SAY -------------------
                    case "say":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        if (arg.StartsWith("\"") && arg.EndsWith("\""))
                        {
                            Console.WriteLine(arg[1..^1]); // print literal string
                        }
                        else
                        {
                            if (variables.ContainsKey(arg))
                                Console.WriteLine(variables[arg]);
                            else
                                Console.WriteLine($"[Error] Variable '{arg}' not found");
                        }
                        break;

                    // ------------------- VARIABLES -------------------
                    case "let":
                        string[] kv = arg.Split('=', 2);
                        if (kv.Length == 2)
                        {
                            string key = kv[0].Trim();
                            string val = kv[1].Trim();

                            // Strip quotes if string
                            if (val.StartsWith("\"") && val.EndsWith("\""))
                                val = val[1..^1];
                            else if (variables.ContainsKey(val))
                                val = variables[val]; // allow assignment from another variable

                            variables[key] = val;
                            // Removed the previous Console.WriteLine; silent creation now
                        }
                        break;

                    case "listvar":
                        Console.ForegroundColor = ConsoleColor.Green;
                        if (variables.Count == 0)
                        {
                            Console.WriteLine("[No variables defined]");
                        }
                        else
                        {
                            foreach (var kvp in variables)
                                Console.WriteLine($"{kvp.Key} = {kvp.Value}");
                        }
                        break;

                    case "clearvar":
                        variables.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("All variables cleared");
                        break;

                    // ------------------- FILES -------------------
                    case "load":
                        if (File.Exists(arg))
                        {
                            string[] lines = File.ReadAllLines(arg);
                            foreach (string line in lines)
                            {
                                if (string.IsNullOrWhiteSpace(line)) continue;
                                string trimmedLine = line.Trim();
                                if (trimmedLine.StartsWith("#")) continue;
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.WriteLine("> " + line);
                                RunCommand(trimmedLine);
                            }
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"File not found: {arg}");
                        }
                        break;

                    case "mkfl":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        File.Create(arg).Close();
                        Console.WriteLine($"File created: {arg}");
                        break;

                    case "mkit":
                    case "mkdir":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Directory.CreateDirectory(arg);
                        Console.WriteLine($"Directory created: {arg}");
                        break;

                    case "go":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        if (Directory.Exists(arg)) Directory.SetCurrentDirectory(arg);
                        Console.WriteLine($"Current directory: {Directory.GetCurrentDirectory()}");
                        break;

                    case "ls":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        foreach (var f in Directory.GetFileSystemEntries(Directory.GetCurrentDirectory()))
                            Console.WriteLine(f);
                        break;

                    case "rmfl":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        if (File.Exists(arg)) { File.Delete(arg); Console.WriteLine($"Deleted: {arg}"); }
                        break;

                    case "rmdir":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        if (Directory.Exists(arg)) { Directory.Delete(arg); Console.WriteLine($"Deleted: {arg}"); }
                        break;

                    case "write":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        string[] writeKv = arg.Split(' ', 2);
                        if (writeKv.Length == 2) { File.WriteAllText(writeKv[0], ReplaceVariables(writeKv[1])); Console.WriteLine($"Written to {writeKv[0]}"); }
                        break;

                    case "read":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        if (File.Exists(arg)) Console.WriteLine(File.ReadAllText(arg));
                        break;

                    // ------------------- MATH -------------------
                    case "add":
                    case "sub":
                    case "mul":
                    case "div":
                    case "pow":
                    case "mod":
                    case "sqrt":
                    case "rand":
                    case "dice":
                    case "roll":
                    case "round":
                    case "floor":
                    case "ceil":
                    case "abs":
                    case "max":
                    case "min":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        RunMath(cmd, arg);
                        break;

                    case "inc":
                        if (variables.ContainsKey(arg) && double.TryParse(variables[arg], out double incVal))
                            variables[arg] = (incVal + 1).ToString();
                        break;

                    case "dec":
                        if (variables.ContainsKey(arg) && double.TryParse(variables[arg], out double decVal))
                            variables[arg] = (decVal - 1).ToString();
                        break;

                    case "len":
                        if (variables.ContainsKey(arg))
                            Console.WriteLine(variables[arg].Length);
                        else
                            Console.WriteLine(arg.Length);
                        break;

                    case "concat":
                        string[] strs = arg.Split(' ');
                        Console.WriteLine(string.Join("", strs));
                        break;

                    // ------------------- CONTROL FLOW -------------------
                    case "if":
                        RunIf(arg);
                        break;

                    case "while":
                        RunWhile(arg);
                        break;

                    case "for":
                        RunFor(arg);
                        break;

                    // ------------------- UTILITY -------------------
                    case "clear": Console.Clear(); break;
                    case "sleep":
                        if (int.TryParse(arg, out int sec)) Thread.Sleep(sec * 1000);
                        break;
                    case "sleepms":
                        if (int.TryParse(arg, out int ms)) Thread.Sleep(ms);
                        break;
                    case "exit": Environment.Exit(0); break;

                    // ------------------- INFO -------------------
                    case "list":
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("All Gravity commands: say, let, listvar, clearvar, input, load, add, sub, mul, div, pow, mod, sqrt, rand, dice, roll, round, floor, ceil, abs, max, min, mkfl, mkit, mkdir, go, ls, rmfl, rmdir, write, read, clear, exit, sleep, sleepms, list, credits, inc, dec, len, concat, if, while, for");
                        break;

                    case "credits":
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("Gravity Interpreter by ChowMeista on GitHub");
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Unknown command");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ------------------- HELPER METHODS -------------------
        static string ReplaceVariables(string input)
        {
            foreach (var kv in variables)
                input = input.Replace("$" + kv.Key, kv.Value);
            return input;
        }

        static void RunMath(string cmd, string arg)
        {
            string[] nums = arg.Split(' ');
            double a = nums.Length > 0 && double.TryParse(ReplaceVariables(nums[0]), out double aa) ? aa : 0;
            double b = nums.Length > 1 && double.TryParse(ReplaceVariables(nums[1]), out double bb) ? bb : 0;

            switch (cmd)
            {
                case "add": Console.WriteLine(a + b); break;
                case "sub": Console.WriteLine(a - b); break;
                case "mul": Console.WriteLine(a * b); break;
                case "div": Console.WriteLine(a / b); break;
                case "pow": Console.WriteLine(Math.Pow(a, b)); break;
                case "mod": Console.WriteLine(a % b); break;
                case "sqrt": Console.WriteLine(Math.Sqrt(a)); break;
                case "rand": Console.WriteLine(new Random().Next((int)a, (int)b + 1)); break;
                case "dice":
                case "roll": Console.WriteLine(new Random().Next(1, (int)a + 1)); break;
                case "round": Console.WriteLine(Math.Round(a)); break;
                case "floor": Console.WriteLine(Math.Floor(a)); break;
                case "ceil": Console.WriteLine(Math.Ceiling(a)); break;
                case "abs": Console.WriteLine(Math.Abs(a)); break;
                case "max": Console.WriteLine(Math.Max(a, b)); break;
                case "min": Console.WriteLine(Math.Min(a, b)); break;
            }
        }

        // ------------------- CONTROL FLOW -------------------
        static void RunIf(string condition) { Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine($"[IF] {condition}"); }
        static void RunWhile(string condition) { Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine($"[WHILE] {condition}"); }
        static void RunFor(string arg) { Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine($"[FOR] {arg}"); }
    }
}

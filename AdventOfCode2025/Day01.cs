using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CLImber;

namespace AdventOfCode2025
{
    [CommandClass("day01")]
    internal class Day01
    {
        [CommandOption("sample", Abbreviation = 's', Description = "Run the sample input")]
        public bool Sample { get; set; }

        [CommandOption("step", Abbreviation = 'p', Description = "Show output of each step")]
        public bool Step { get; set; }

        [CommandOption("part2", Abbreviation = '2', Description = "Run part 2 solution.")]
        public bool Part2 { get; set; }

        [CommandHandler()]
        public void Run()
        {
            List<string> instructions = new List<string>();
            if (Sample)
            {
                instructions = SampleInput();
            }
            else
            {
                instructions = ActualInput();
            }

            SafeDial dial = new SafeDial();
            string direction = string.Empty;
            int distance = 0;
            foreach (string instruction in instructions)
            {
                direction = instruction.Substring(0, 1);
                distance = int.Parse(instruction.Substring(1));
                if (direction.CompareTo("L") == 0)
                {
                    dial.TurnLeft(distance);
                }
                else
                {
                    dial.TurnRight(distance);
                }

                if (Step)
                {
                    Console.WriteLine($"{instruction} - Position: {dial.Position}; Zero Count: {dial.ZeroCount}; Pass Zero Count: {dial.PassZeroCount}");
                }
            }

            Console.WriteLine($"End position: {dial.Position}");
            Console.WriteLine($"End on Zero Count: {dial.ZeroCount}");
            if (Part2)
            {
                Console.WriteLine($"Pass Zero Count: {dial.PassZeroCount}");
            }
        }

        private List<string> ActualInput()
        {
            List<string> instructions = new List<string>();
            using (System.IO.StreamReader sr = new StreamReader("Day01_Input.txt"))
            {
                while (!sr.EndOfStream)
                {
                    instructions.Add(sr.ReadLine());
                }
                sr.Close();
            }
            return instructions;
        }

        private List<string> SampleInput()
        {
            return new List<string>()
            {
                "L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82"
            };

        }
    }
}

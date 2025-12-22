namespace AdventOfCode2025
{
    internal class SafeDial
    {
        public int MaxNumber { get; private set; }
        public int Position { get; private set; }
        public int ZeroCount { get; private set; }

        public int PassZeroCount { get; private set; }

        private int _startPosition;
        private int _lastPosition;
        public SafeDial(int maxNumber = 99, int startPosition = 50)
        {
            MaxNumber = maxNumber;
            _startPosition = startPosition;
            Reset();
        }

        public void Reset()
        {
            Position = _startPosition;
            _lastPosition = _startPosition;
            ZeroCount = 0;
            PassZeroCount = 0;
        }

        public void TurnRight(int number)
        {
            _lastPosition = Position;
            int remainder = number % (MaxNumber + 1);
            PassZeroCount += (number - remainder) / (MaxNumber + 1);
            Position += remainder;

            if (Position > MaxNumber)
            {
                Position -= MaxNumber;
                Position--;
                if ((_lastPosition != 0) && (Position != 0))
                {
                    PassZeroCount++;
                }
            }

            if (Position == 0)
            {
                ZeroCount++;
                PassZeroCount++;
            }
        }

        public void TurnLeft(int number)
        {
            _lastPosition = Position;
            int remainder = number % (MaxNumber + 1);
            PassZeroCount += (number - remainder) / (MaxNumber + 1);
            Position -= remainder;
            //Position -= number;

            if (Position < 0)
            {
                Position = MaxNumber + Position + 1;
                if ((_lastPosition != 0) && (Position != 0))
                {
                    PassZeroCount++;
                }
            }

            if (Position == 0)
            {
                ZeroCount++;
                PassZeroCount++;
            }
        }

    }
}

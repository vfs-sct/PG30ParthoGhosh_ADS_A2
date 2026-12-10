using System;

namespace ADS.A2
{
    public class Player : IComparable<Player>
    {
        public string Name;
        public int Score;

        public Player(string name, int score)
        {
            Name = name;
            Score = score;
        }

        public int CompareTo(Player other)
        {
            return Score.CompareTo(other.Score);
        }

        public override string ToString()
        {
            return $"{Name} ({Score})";
        }
    }
}

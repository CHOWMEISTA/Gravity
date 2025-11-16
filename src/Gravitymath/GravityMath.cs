using System;

namespace GravityMath
{
    public static class MathLib
    {
        public static double Add(double a, double b) => a + b;
        public static double Sub(double a, double b) => a - b;
        public static double Mul(double a, double b) => a * b;
        public static double Div(double a, double b) => a / b;
        public static double Pow(double a, double b) => Math.Pow(a, b);
        public static double Mod(double a, double b) => a % b;
        public static double Sqrt(double a) => Math.Sqrt(a);
        private static Random rnd = new Random();
        public static int Rand(int min, int max) => rnd.Next(min, max + 1);
    }
}

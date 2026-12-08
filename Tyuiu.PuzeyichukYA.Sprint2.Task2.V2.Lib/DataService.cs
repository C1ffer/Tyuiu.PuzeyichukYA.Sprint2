using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.PuzeyichukYA.Sprint2.Task2.V2.Lib
{
    public class DataService : ISprint2Task2V2
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool res;

            if (y == 3 && (x >= 3 && x <= 5 || x >= 9 && x <= 10 || x == 12)) res = true;
            else if (y == 4 && (x == 5 || x >= 9 && x <= 10 || x == 12)) res = true;
            else if (y == 5 && (x >= 5 && x <= 10 || x == 12)) res = true;
            else if (y == 6 && (x >= 3 && x <= 10 || x >= 12 && x <= 13)) res = true;
            else if (y == 7 && (x >= 3 && x <= 4 || x >= 8 && x <= 13)) res = true;
            else if (y == 8 && x >= 8 && x <= 13) res = true;
            else if (y == 9 && x >= 7 && x <= 12) res = true;
            else if (y == 10 && x >= 8 && x <= 9) res = true;
            else if (y == 11 && x >= 3 && x <= 9) res = true;
            else if ((y == 12 || y == 13) && x >= 4 && x <= 7) res = true;
            else res = false;

            return res;
        }
    }
}
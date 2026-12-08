using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.PuzeyichukYA.Sprint2.Task1.V16.Lib
{
    public class DataService : ISprint2Task1V16
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] res = new bool[6];

            res[0] = a == c + 1 | b < d;
            res[1] = a != c & b >= a;
            res[2] = a <= d || c > d;
            res[3] = a - d == 8 && b <= c;
            res[4] = !(a + d > b);
            res[5] = a > c ^ d < b;

            return res;
        }
    }
}
/* You have a long flowerbed in which some of the plots are planted, 
 * and some are not. However, flowers cannot be planted in adjacent plots.
Given an integer array flowerbed containing 0's and 1's, where 0 means
empty and 1 means not empty, and an integer n, return true if n new flowers 
can be planted in the flowerbed without violating the no-adjacent-flowers rule
and false otherwise.
Example 1:
Input: flowerbed = [1,0,0,0,1], n = 1
Output: true
Example 2:
Input: flowerbed = [1,0,0,0,1], n = 2
Output: false
*/

class Program
{
    public static bool PlantFlowers(int[] flowers, int p)
    {
        int count = 0;

        for (int i = 0; i < flowers.Length; i++)
        {
            if (flowers[i] == 0)
            {
                bool emptyLeft = (i == 0) || (flowers[i - 1] == 0);
                bool emptyRight = (i == flowers.Length - 1) || (flowers[i + 1] == 0);

                if (emptyLeft && emptyRight)
                {
                    count++;
                    i++;
                }
            }

            if (count >= p) return true;
        }

        return count >= p;
    }

    static bool CanPlaceFlowersFormula(int[] flowerbed, int n)
    {
        int maxFlowers = 0;
        int zeros = 1; // start with 1 to handle edge at the beginning

        for (int i = 0; i < flowerbed.Length; i++)
        {
            if (flowerbed[i] == 0)
            {
                zeros++;
            }
            else
            {
                // bounded by a flower, add flowers possible 
                maxFlowers += (zeros - 1) / 2;
                zeros = 0;
            }
        }

        zeros++; // handle the end edge
        maxFlowers += (zeros - 1) / 2;

        return maxFlowers >= n;
    }
    public static void Main(string[] args)
    {
        int[] flowerbed = { 1, 0, 0, 0, 1 };
        int n = 1;
        Console.WriteLine(PlantFlowers(flowerbed, n));

        int[] flowerbed2 = { 1, 0, 0, 0, 1 };
        int n2 = 1;
        Console.WriteLine(CanPlaceFlowersFormula(flowerbed2, n2));
    }
}
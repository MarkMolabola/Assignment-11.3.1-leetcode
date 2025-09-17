namespace Assignment_11._3._1_leetcode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] prices = { 7, 1, 5, 3, 6, 4 };
            Console.Write(MaxProfit(prices));
        }
        public static int MaxProfit(int[] prices)
        {
            int minPrice = int.MaxValue;
            int maxProfit = 0;
            foreach (int price in prices)
            {
                if (price < minPrice)
                {
                    minPrice = price;
                }
                else if (price - minPrice > maxProfit)
                {
                    maxProfit = price - minPrice;
                }
            }
            return maxProfit;
        }

        //public static int MaxProfit1(int[] prices)
        //{
        //    int maxProfit = 0;
        //    for (int i = 0; i < prices.Length - 1; i++)
        //    {
        //        for (int j = i + 1; j < prices.Length; j++)
        //        {
        //            if (prices[j] - prices[i] > maxProfit)
        //            {
        //                maxProfit = prices[j] - prices[i];
        //            }
        //        }
        //    }
        //    return maxProfit;
        //}
    }
}

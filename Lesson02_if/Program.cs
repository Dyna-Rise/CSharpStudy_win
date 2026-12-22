namespace Lesson02_if
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //変数moneyに所持金を代入
            int money =6000;

            //変数stockに在庫数を入力
            int stock = 10;

            //もしも所持金(money)が5000円以上ならば、"チョコケーキを買うぞ！"
            if (money >= 5000 && stock > 0)
            {
                Console.WriteLine("チョコケーキを買うぞ！");
            }
            else if(money >= 1000)
            {
                Console.WriteLine("シュークリームを買うぞ！");
            }
            else
            {
                Console.WriteLine("豆腐を買うぞ！");
            }

            bool child = true; //true or false

            //もしも子どもであればおまけの飴ちゃんゲット
            if (child)
            {
                Console.WriteLine("飴ちゃんGET！");
            }
        }
    }
}

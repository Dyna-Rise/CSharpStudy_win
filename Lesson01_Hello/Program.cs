namespace Lesson01_Hello
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //自動整列
            //選択した範囲において
            //(Ctl + A)
            //Ctl + K で待機モードの後
            //Ctl + F
            //拡大・縮小 Ctl + マウスホイール

            int math = 80; //数学の点数
            int english = 66; //英語の点数
            int history = 95; //歴史の点数

            //平均値を計算して表示
            float average = (math + english + history) / 3.0f;
            Console.WriteLine("平均は" + average + "点");

            int science = 70; //理科の点数

            //理科に特別加点で5点上乗せ
            science += 5;

            //4教科合計
            int sum = math + english + history + science;

            //合計点に1点加点修正
            sum++;

            //「4教科合計は○○点でした」とコンソールに出す
            Console.WriteLine("4教科合計は" + sum + "点でした");
        }
    }
}

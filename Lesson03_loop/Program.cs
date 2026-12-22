namespace Lesson03_loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //自動整列
            //Ctl + A
            //Ctl + K 待機モード中に
            //Ctl + F

            //行複製 Ctl + D

            float[] weights = new float[10];
            weights[0] = 41.2f;
            weights[1] = 42.5f;
            weights[2] = 44.9f;
            weights[3] = 43.2f;
            weights[4] = 45.1f;
            weights[5] = 43.2f;
            weights[6] = 42.7f;
            weights[7] = 41.3f;
            weights[8] = 42.7f;
            weights[9] = 43.3f;

            //Console.WriteLine(weights[3]);

            for (int i = 0; i < weights.Length; i++)
            {
                Console.WriteLine(i + 1 + "日目：" + weights[i]);
            }



            Random rand = new Random(); //ランダム値が扱える変数
            //int omikuji = rand.Next(0, 3); //ランダムな数字の結果をint型の変数omikujiに代入
            int omikuji;

            //引いた数によって出力結果が違う
            //if(omikuji == 0)
            //{
            //    Console.WriteLine("大吉を引いた");
            //}
            //else if(omikuji == 1)
            //{
            //    Console.WriteLine("吉を引いた");
            //}
            //else
            //{
            //    Console.WriteLine("凶を引いた");
            //}

            int Omikuji(int value)
            {
                if (value == 0)
                {
                    //0,1,2まで
                    omikuji = rand.Next(0, 3);
                }
                else
                {
                    //0,1,2,3まで
                    omikuji = rand.Next(0, 4);
                }

                if (omikuji == 0)
                {
                    Console.WriteLine("大吉を引いた");
                }
                else if (omikuji == 1)
                {
                    Console.WriteLine("吉を引いた");
                }
                else if(omikuji == 2)
                {
                    Console.WriteLine("凶を引いた");
                }
                else
                {
                    Console.WriteLine("大凶！！！を引いた");
                }

                return omikuji; //処理の中で決まったデータを戻す
            }

            do
            {
                int x = Omikuji(0);
            } while (omikuji != 0);
        }
    }
}

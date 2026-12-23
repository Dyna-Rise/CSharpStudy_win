namespace Lesson04_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //player1のインスタンスを作り、名前と体力を代入
            Player player1 = new Player("たかし",100);
            //player1.name = "たかし";
            //player1.hp = 100;

            player1.Attack(); //player1が攻撃する

            //player2のインスタンスを作り、名前と体力を代入
            Player player2 = new Player();
            player2.Name = "ひろし";
            player2.SetHp(50);
            player2.Hp = 150;

            player2.Defense(); //player2が防御する

            //enemy1のインスタンスをつくり、hpは10
            Enemy enemy1 = new Enemy();
            enemy1.hp = 10;

            //enemy1の攻撃
            enemy1.Attack();

        }
    }
}

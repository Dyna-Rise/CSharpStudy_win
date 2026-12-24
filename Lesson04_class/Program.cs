namespace Lesson04_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player.DisplayGameStatus();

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

            Warrior warrior1 = new Warrior();
            warrior1.Name = "まもる";
            warrior1.Attack();
            warrior1.HyperAttack();

            Mage mage1 = new Mage();
            mage1.Name = "ちひろ";
            mage1.Attack();
            mage1.MagicAttack();

            Player.gameStatus = "GameEnd";
            Player.DisplayGameStatus();

        }
    }
}

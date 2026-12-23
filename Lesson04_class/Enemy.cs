using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_class
{
    internal class Enemy
    {
        //変数hp
        public int hp;

        //Attackメソッド
        public void Attack()
        {
            Console.WriteLine("敵の攻撃！");
        }

        //Escapeメソッド
        public void Escape()
        {
            Console.WriteLine("逃げられた！");
        }

    }
}

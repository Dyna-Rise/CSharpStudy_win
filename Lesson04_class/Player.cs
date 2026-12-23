using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_class
{
    internal class Player
    {
        public string name; //プレイヤーの名前
        public int hp; //プレイヤーの体力

        //攻撃メソッド
        public void Attack()
        {
            Console.WriteLine(this.name + "は攻撃した");
        }

        //防御メソッド
        public void Defense()
        {
            Console.WriteLine(this.name + "は防御した");
        }
    }
}

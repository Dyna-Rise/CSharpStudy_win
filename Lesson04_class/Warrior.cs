using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_class
{
    internal class Warrior:Player
    {
        protected int speed;

        public void HyperAttack()
        {
            Console.WriteLine("すんごい攻撃！");
        }

        public override void Attack()
        {
            Console.WriteLine(Name + "はなかなかの攻撃をした！");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_class
{
    internal class Mage : Player
    {
        protected int magicPW;

        //Attackのオーバーライド
        //○○は弱い攻撃をした
        public override void Attack()
        {
            Console.WriteLine(Name + "は弱い攻撃をした");
        }

        //MagicAttackメソッド
        //魔法攻撃をした！
        public void MagicAttack()
        {
            Console.WriteLine("魔法攻撃をした！");
        }


    }
}

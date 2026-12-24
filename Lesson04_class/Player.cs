using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_class
{
    internal class Player
    {
        public static string gameStatus = "Playing";

        private string name; //プレイヤーの名前
        private int hp; //プレイヤーの体力

        //Playerコンストラクタの改造
        //public Player()
        //{
        //    this.name = "名無し";
        //    this.hp = 100;
        //}
        public Player() : this("名無し", 100) { }
        public Player(string name,int hp)
        {
            this.name = name; //引数nameをメンバ変数(this)nameに代入
            this.hp = hp;  //引数hpをメンバ変数(this)hpに代入
        }

        //hp変数に値を代入する hpのアクセサとなるメソッド作成
        public void SetHp(int hp)
        {
            this.hp = hp;
            //バリデーション部分をつくる
            if(this.hp < 0)
            {
                this.hp = 0;
            }
        }

        //hp変数の値を取得する
        public int GetHp()
        {
            return this.hp;
        }

        //変数nameを扱えるプロパティ
        public string Name
        {
            set
            {
                this.name = value; //Nameというプロパティに代入した値をvalueと定義する
                if(this.name == "")
                {
                    this.name = "名無し";
                }
            }
            get
            {
                return this.name;
            }
        }

        //変数hpを扱えるプロパティ　Hp
        public int Hp
        {
            set
            {
                this.hp = value;
                if(this.hp < 0)
                {
                    this.hp = 0;
                }
            }
            get
            {
                return this.hp;
            }
        }

        //攻撃メソッド
        public virtual void Attack()
        {
            Console.WriteLine(this.name + "は攻撃した");
        }
        
        //防御メソッド
        public void Defense()
        {
            Console.WriteLine(this.name + "は防御した");
        }


        public static void DisplayGameStatus()
        {
            Console.WriteLine("現在のゲームステータス：" + gameStatus);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace _01_MainSubjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Yazdırma Komutları

            //Çalışıyor


            //    Console.WriteLine("Merhaba Dünya");
            //    Console.Write("Sea Beyler Türk warmi");
            // Console.WriteLine("***** Yemek Çeşitleri *****");
            //  Console.WriteLine();
            // Console.WriteLine("1-Çorbalar");
            // Console.WriteLine("2-Ana Yemekler");
            // Console.WriteLine("3-Soğuk Başlangıçlar");
            // Console.WriteLine("4-Salatalar");
            // Console.WriteLine("5-Tatlılar");
            // Console.WriteLine("6-içeçekler");
            // Console.WriteLine();
            //  Console.WriteLine("***** Yemek Çeşitleri *****");

            #endregion

            #region Değişkenler

            // Çalışıyor 


            //string PlayerName;
            //string PlayerScore;
            //string PlayerUsedbullets;
            //string PlayerKillCount;
            //string Playerdeadcount;
            //string PlayerHelped;


            //PlayerName = "Player 1";
            //PlayerScore = "500";
            //PlayerUsedbullets = "294";
            //Playerdeadcount = "12";
            //PlayerHelped = "2";
            //PlayerKillCount = "23";





            //Console.WriteLine("SCORE BOARD");
            //Console.WriteLine("--------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("Player Name = " + PlayerName);
            //Console.WriteLine("Player Score = " + PlayerScore);
            //Console.WriteLine("Number of Rounds Fired = " + PlayerUsedbullets);
            //Console.WriteLine("Kill = " + PlayerKillCount);
            //Console.WriteLine("Dead = " + Playerdeadcount);
            //Console.WriteLine("Assist = " + PlayerHelped);

            //PlayerName = "Player 2";
            //PlayerScore = "531";
            //PlayerUsedbullets = "300";
            //Playerdeadcount = "10";
            //PlayerHelped = "4";
            //PlayerKillCount = "22";

            //Console.WriteLine("--------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("Player Name = " + PlayerName);
            //Console.WriteLine("Player Score = " + PlayerScore);
            //Console.WriteLine("Number of Rounds Fired = " + PlayerUsedbullets);
            //Console.WriteLine("Kill = " + PlayerKillCount);
            //Console.WriteLine("Dead = " + Playerdeadcount);
            //Console.WriteLine("Assist = " + PlayerHelped);

            //PlayerName = "Player 3";
            //PlayerScore = "231";
            //PlayerUsedbullets = "150";
            //Playerdeadcount = "20";
            //PlayerHelped = "5";
            //PlayerKillCount = "12";

            //Console.WriteLine("--------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("Player Name = " + PlayerName);
            //Console.WriteLine("Player Score = " + PlayerScore);
            //Console.WriteLine("Number of Rounds Fired = " + PlayerUsedbullets);
            //Console.WriteLine("Kill = " + PlayerKillCount);
            //Console.WriteLine("Dead = " + Playerdeadcount);
            //Console.WriteLine("Assist = " + PlayerHelped);

            //PlayerName = "Player 4";
            //PlayerScore = "01";
            //PlayerUsedbullets = "00";
            //Playerdeadcount = "2";
            //PlayerHelped = "0";
            //PlayerKillCount = "0";

            //Console.WriteLine("--------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("Player Name = " + PlayerName);
            //Console.WriteLine("Player Score = " + PlayerScore);
            //Console.WriteLine("Number of Rounds Fired = " + PlayerUsedbullets);
            //Console.WriteLine("Kill = " + PlayerKillCount);
            //Console.WriteLine("Dead = " + Playerdeadcount);
            //Console.WriteLine("Assist = " + PlayerHelped);
            #endregion

            #region Değişkenlerin Son Hali

            //Çalışıyor

            string PlayerName;


            PlayerName = "Player 1";
            int PlayerScore;











            int KillScore = 20;
            int DeadScore = -4;
            int AssistScore = 3;
            int KnifekillScore = 50;


            int KillCount = 24;
            int DeadCount = 6;
            int KnifekillCount = 4;
            int AssistCount = 3;

            int TotalScore = KillCount * KillScore + DeadCount * DeadScore + KnifekillCount * KnifekillScore + AssistCount * AssistScore;
            Console.WriteLine("SCORE");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine();
            Console.WriteLine("Player Name = " + PlayerName);
            Console.WriteLine("Player Score = " + TotalScore);
            Console.WriteLine("Kill = " + KillCount);
            Console.WriteLine("Dead = " + DeadCount);
            Console.WriteLine("Assist = " + AssistCount);
            PlayerScore = TotalScore;


            #endregion
            Console.Read();

        }
    }
}

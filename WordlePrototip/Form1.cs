using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordlePrototip
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // oyuncunun bu soruda bilmesini istedigim kelimeyi rastgele ayarlama kısmı
        string[] words = { "SAKIZ", "KANIT", "BARIŞ", "EKMEK", "AKALİ", "KAYIŞ", "PARİS", "MESSİ", "KAHVE", "TEYİP", "KALAS", "IRMAK", "ILGAZ", "ILICA", "ÇANTA", "TAHTA", "RADYO", "DOLAP", "KAĞIT", "SALEP" };
        string targetWord; // oyuncunun tahmin etmeye çalışacağı kelime
        public string trueword; // oyuncunun bilmesi gereken kelime

        Button[] row1;
        Button[] row2;
        Button[] row3;
        Button[] row4;
        Button[] row5;
        Button[] row6;

        
        // baslangic degerleri
        int activeRow = 0;   // şuan hangi satırdayız 
        int activeColumn = 0;   // satırda kaçıncı kolondayız

        private void Form1_Load(object sender, EventArgs e)
        {
            // oyuncunun bilecegi kelimeyi rastgele secme kismi
            Random rnd = new Random();
            targetWord = words[rnd.Next(words.Length)];
            trueword = targetWord;

            // SATİR DİZİLERİ ATAMA
            row1 = new Button[] { btn1, btn2, btn3, btn4, btn5 };
            row2 = new Button[] { btn6, btn7, btn8, btn9, btn10 };
            row3 = new Button[] { btn11, btn12, btn13, btn14, btn15 };
            row4 = new Button[] { btn16, btn17, btn18, btn19, btn20 };
            row5 = new Button[] { btn21, btn22, btn23, btn24, btn25 };
            row6 = new Button[] { btn26, btn27, btn28, btn29, btn30 };

            // SATİR BUTONLARİ ENABLED YAPMA
            Button[] butonlar = {btn1,btn2,btn3,btn4,btn5,btn6,btn7,btn8,btn9,btn10,btn11,btn12,btn13,
            btn14,btn15,btn16,btn17,btn18,btn19,btn20,btn21,btn22,btn23,btn24,btn25,btn26,btn27,btn28,
            btn29,btn30}; 
            for (int i = 0; i < butonlar.Length; i++)
            {
                butonlar[i].Enabled = false; // Yukardaki 30 butona tıklayamamalıyız.
            }
        }

        private void AddLetter(string Letter)
        {
            if (activeColumn < 5) // 1 kelime 5 harften olusacak => 0 1 2 3 4
            {
                if (activeRow == 0) // ilk satir
                {
                    row1[activeColumn].Text = Letter;
                }
                else if (activeRow == 1) // ikinci satir
                {
                    row2[activeColumn].Text = Letter;
                }
                else if (activeRow == 2) // üçüncü satir
                {
                    row3[activeColumn].Text = Letter;
                }
                else if (activeRow == 3) // dördüncü satir
                {
                    row4[activeColumn].Text = Letter;
                }
                else if (activeRow == 4) // beşinci satir
                {
                    row5[activeColumn].Text = Letter;
                }
                else if (activeRow == 5) // altıncı satir
                {
                    row6[activeColumn].Text = Letter;
                }

                activeColumn++; // bir sonraki kolona geç
            }
        }

        // BASILAN HARFE GORE HARF YERLESTIRME KISMI
        private void btnE_Click(object sender, EventArgs e)
        {
            AddLetter("E");
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            AddLetter("R");
        }

        private void btnT_Click(object sender, EventArgs e)
        {
            AddLetter("T");
        }

        private void btnY_Click(object sender, EventArgs e)
        {
            AddLetter("Y");
        }

        private void btnU_Click(object sender, EventArgs e)
        {
            AddLetter("U");
        }

        private void btnI_Click(object sender, EventArgs e)
        {
            AddLetter("I");
        }

        private void btnO_Click(object sender, EventArgs e)
        {
            AddLetter("O");
        }

        private void btnP_Click(object sender, EventArgs e)
        {
            AddLetter("P");
        }

        private void btnG2_Click(object sender, EventArgs e)
        {
            AddLetter("Ğ");
        }

        private void btnU2_Click(object sender, EventArgs e)
        {
            AddLetter("Ü");
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            AddLetter("A");
        }

        private void btnS_Click(object sender, EventArgs e)
        {
            AddLetter("S");
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            AddLetter("D");
        }

        private void btnF_Click(object sender, EventArgs e)
        {
            AddLetter("F"); 
        }

        private void btnG_Click(object sender, EventArgs e)
        {
            AddLetter("G");
        }

        private void btnH_Click(object sender, EventArgs e)
        {
            AddLetter("H");
        }

        private void btnJ_Click(object sender, EventArgs e)
        {
            AddLetter("J");
        }

        private void btnK_Click(object sender, EventArgs e)
        {
            AddLetter("K");
        }

        private void btnL_Click(object sender, EventArgs e)
        {
            AddLetter("L");
        }

        private void btnS2_Click(object sender, EventArgs e)
        {
            AddLetter("Ş");
        }

        private void btnI2_Click(object sender, EventArgs e)
        {
            AddLetter("İ");
        }

        private void btnZ_Click(object sender, EventArgs e)
        {
            AddLetter("Z");
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            AddLetter("C");
        }

        private void btnV_Click(object sender, EventArgs e)
        {
            AddLetter("V");
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            AddLetter("B");
        }

        private void btnN_Click(object sender, EventArgs e)
        {
            AddLetter("N");
        }

        private void btnM_Click(object sender, EventArgs e)
        {
            AddLetter("M");
        }

        private void btnO2_Click(object sender, EventArgs e)
        {
            AddLetter("Ö");
        }

        private void btnC2_Click(object sender, EventArgs e)
        {
            AddLetter("Ç");
        }

        // YAPILAN TAHMINI KONTROL ETME KISMI
        private void btnEnter_Click(object sender, EventArgs e)
        {
            // 5 harf girilmediyse uyarı ver
            if (activeColumn < 5)
            {
                MessageBox.Show("You must enter 5 letters!");
                return;
            }
            
            // oyuncunun tahminini stringe atama
            string guessword = "";
            if (activeRow == 0)
            {
                foreach (Button btn in row1)
                {
                    guessword += btn.Text;
                }
            }
            else if (activeRow == 1)
            {
                foreach (Button btn in row2)
                {
                    guessword += btn.Text;
                }
            }
            else if (activeRow == 2)
            {
                foreach (Button btn in row3)
                {
                    guessword += btn.Text;
                }
            }
            // ayni kodun daha clean hali
            else if(activeRow == 3) foreach (Button btn in row4) guessword += btn.Text;
            else if (activeRow == 4) foreach (Button btn in row5) guessword += btn.Text;
            else if (activeRow == 5) foreach (Button btn in row6) guessword += btn.Text;

            // renk kontrolu
            CheckColors(guessword);

            // tahmin dogru mu degil mi kontrolu
            if (guessword == trueword)
            {
                MessageBox.Show("True Answer! You found the word!!!");
                MessageBox.Show("You can play the game again to click RESTART !");
                return;
            }

            //tahmin yanlıs ise diger satira geçme
            activeRow++;
            activeColumn = 0;

            // eger oyuncu 6 satirda da kelimeyi bulamadıysa oyun biter
            if (activeRow > 5)
            {
                MessageBox.Show("Game Over! The word was " + trueword);
                MessageBox.Show("You can play the game again to click RESTART !");
            }
        }

        // RENK KONTROLU SIRASINDA AKTIF SATIRDAKI(KONTROL ETTIGIMIZ SATIR) TUM HARFLERI ALIR
        // ONEMLI
        private Button[] GetActiveRowLetters() // fonksiyonu dizi turunde olusturduk
        {
            // aktif satirdaki yazilan harfleri daha sfnin en basinda tanimladigimiz
            // row dizilerinden aliyoruz
            if (activeRow == 0) return row1;
            else if (activeRow == 1) return row2;
            else if (activeRow == 2) return row3;
            else if (activeRow == 3) return row4;
            else if (activeRow == 4) return row5;
            else return row6;
        }

        // RENK KONTROLU YAPIYORUZ
        private void CheckColors(string guess)
        {
            Button[] activeRowLetters = GetActiveRowLetters();
            string tempWord = trueword; // hedef kelimenin kopyası, harfleri işaretlemek için

            // 1️) Yeşil  doğru pozisyon
            for (int i = 0; i < guess.Length; i++)
            {
                if (guess[i] == tempWord[i])
                {
                    activeRowLetters[i].BackColor = Color.LimeGreen;
                    tempWord = tempWord.Remove(i, 1).Insert(i, "_"); // kullanıldı işaretle
                }                                                    // tempword guncellendi 
            }

            // 2️) Sarı  doğru harf, yanlış pozisyon
            for (int i = 0; i < guess.Length; i++)
            {
                if (activeRowLetters[i].BackColor != Color.LimeGreen && tempWord.Contains(guess[i]))
                {
                    activeRowLetters[i].BackColor = Color.Yellow;
                    int index = tempWord.IndexOf(guess[i]);
                    tempWord = tempWord.Remove(index, 1).Insert(index, "_"); // tekrar kullanılmasın
                }                                                            // isaretlendi ve guncellendi
            }

            // 3️) Gri  kelimede yok
            for (int i = 0; i < guess.Length; i++)
            {
                if (activeRowLetters[i].BackColor != Color.LimeGreen && activeRowLetters[i].BackColor != Color.Yellow)
                {
                    activeRowLetters[i].BackColor = Color.Silver;
                }
            }
        }


        // YAZDIGIMIZ HARFLERI GERI ALMA KISMI
        private void btnGeri_Click(object sender, EventArgs e)
        {
            // eger activeColumn 0 dan fazla ise demek ki en az bir harf yazılmış ve activeColumn olan
            // yer bos demektir ve oraya harf yazmamiz bekleniyodur. Bu durumda yazdigimiz son harf
            // activeColumn-- deki harftir ve silmemiz gereken harf burasidir.
            if (activeColumn > 0)
            {
                activeColumn--; // bir önceki kolona geç(son yazılan harfin old kolonu bulucaz)

                if (activeRow == 0) row1[activeColumn].Text = "";
                else if (activeRow == 1) row2[activeColumn].Text = "";
                else if (activeRow == 2) row3[activeColumn].Text = "";
                else if (activeRow == 3) row4[activeColumn].Text = "";
                else if (activeRow == 4) row5[activeColumn].Text = "";
                else if (activeRow == 5) row6[activeColumn].Text = "";
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            // oyuncunun bilecegi kelimeyi rastgele secme kismi
            Random rnd = new Random();
            targetWord = words[rnd.Next(words.Length)];
            trueword = targetWord;

            // baslangic degerlerini sifirladik, cunku oyun yeniden basliyor
            activeRow = 0;
            activeColumn = 0;


            // oyuna yeniden baslayinca kutudaki harfleri temizleme kismi
            foreach (Button b in row1)
            {
                b.Text = "";
                b.BackColor = Color.White;
               
            }

            foreach (Button b in row2)
            {
                b.Text = "";
                b.BackColor = Color.White;
                
            }

            foreach (Button b in row3)
            {
                b.Text = "";
                b.BackColor = Color.White;
                
            }

            foreach (Button b in row4)
            {
                b.Text = "";
                b.BackColor = Color.White;
                
            }

            foreach (Button b in row5)
            {
                b.Text = "";
                b.BackColor = Color.White;
                
            }

            foreach (Button b in row6)
            {
                b.Text = "";
                b.BackColor = Color.White;
                
            }
        }
    }
}

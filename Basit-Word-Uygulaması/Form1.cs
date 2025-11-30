namespace Basit_Word_Uygulaması
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog.Font;
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionColor = colorDialog.Color;
            }
        }
        private void sözcükKaydırmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.WordWrap = !richTextBox1.WordWrap;
            sözcükKaydırmaToolStripMenuItem.Checked = richTextBox1.WordWrap;
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // "new SaveFileDialog()" demiyoruz, aşağı eklediğimizi kullanıyoruz.

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Dosya uzantısı kontrolü
                if (saveFileDialog1.FileName.EndsWith(".txt"))
                {
                    richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                }
                else
                {
                    richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);
                }
            }
        }

        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Pencereyi aç ve kullanıcı bir dosya seçip "Tamam" dedi mi kontrol et
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Eğer seçilen dosya .txt (Düz Metin) ise
                    if (openFileDialog1.FileName.EndsWith(".txt"))
                    {
                        richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        // Değilse RTF (Zengin Metin) olarak yükle
                        richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                    }
                }
                catch (Exception)
                {
                    // Eğer bozuk bir dosya veya resim dosyası açmaya çalışırsa program çökmesin diye uyarı verelim
                    MessageBox.Show("Bu dosya formatı desteklenmiyor veya dosya bozuk.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eğer RichTextBox boşsa soru sormadan direkt kapansın (Kullanıcı deneyimi için iyidir)
            if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                return;
            }

            // Mesaj kutusunu göster (Evet, Hayır, İptal butonları ile)
            DialogResult cevap = MessageBox.Show("Çıkmadan önce değişiklikleri kaydetmek ister misiniz?",
                                                 "Çıkış Onayı",
                                                 MessageBoxButtons.YesNoCancel,
                                                 MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                // "Evet" derse: Senin daha önce yaptığın Kaydet butonuna sanal olarak tıklar
                // Buradaki 'kaydetToolStripMenuItem' ismini kendi butonunun ismiyle kontrol et!
                kaydetToolStripMenuItem.PerformClick();
            }
            else if (cevap == DialogResult.Cancel)
            {
                // "İptal" derse: Kapanma işlemini DURDUR
                e.Cancel = true;
            }
            // "Hayır" derse kod hiçbir şeye karışmaz ve form normal şekilde kapanır.
        }
    }
}

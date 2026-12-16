using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Drawing.Imaging;
using MessagingToolkit.QRCode;
using MessagingToolkit.QRCode.Codec;
using MessagingToolkit.QRCode.Codec.Data;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.BarCodes;


namespace GAZ_Etiket
{
    public partial class Etiket : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public Etiket()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread.Sleep(3000);
        }
        private Image KareKodOlustur(string giris, int kkDuzey)
        {
            var deger = giris;
            MessagingToolkit.QRCode.Codec.QRCodeEncoder qe = new MessagingToolkit.QRCode.Codec.QRCodeEncoder();
            qe.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
            qe.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.L;
            qe.QRCodeVersion = kkDuzey;
            System.Drawing.Bitmap bm = qe.Encode(deger);
            return bm;
        }
        public string StringReplace(string text)
        {
            text = text.Replace("İ", "I");
            text = text.Replace("ı", "i");
            text = text.Replace("Ğ", "G");
            text = text.Replace("ğ", "g");
            text = text.Replace("Ö", "O");
            text = text.Replace("ö", "o");
            text = text.Replace("Ü", "U");
            text = text.Replace("ü", "u");
            text = text.Replace("Ş", "S");
            text = text.Replace("ş", "s");
            text = text.Replace("Ç", "C");
            text = text.Replace("ç", "c");
            return text;
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
              //  pictureBox1.Image = KareKodOlustur(StringReplace(textBox1.Text ), 4);


                this.pictureBox1.Image = null;

                BarCode barCode = new BarCode();
                barCode.Symbology = Symbology.QRCode;
                barCode.CodeText = StringReplace(textBox1.Text) ;
                barCode.BackColor = Color.White;
                barCode.ForeColor = Color.Black;
                barCode.RotationAngle = 0;
                barCode.CodeBinaryData = Encoding.Default.GetBytes(barCode.CodeText);
                barCode.Options.QRCode.CompactionMode = QRCodeCompactionMode.Byte;
                barCode.Options.QRCode.ErrorLevel = QRCodeErrorLevel.Q;
                barCode.Options.QRCode.ShowCodeText = false;
                barCode.DpiX = 72;
                barCode.DpiY = 72;
                barCode.Module = 2f;

                this.pictureBox1.Image = barCode.BarCodeImage;
            }
            catch
            {
                MessageBox.Show("URL adresiniz için Kare kod oluşturulamadı.", "Hata !");
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            //QRCodeDecoder decoder = new QRCodeDecoder();
            //textBox1.Text = decoder.decode(new QRCodeBitmapImage(pictureBox1.Image as Bitmap));
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            QRCodeDecoder decoder = new QRCodeDecoder();
            XtraReport1 report = new XtraReport1();
            
            //report.PrintingSystem.ShowMarginsWarning = false;
            //report.xrPictureBox1.ImageSource = new ImageSource(new Bitmap("C:\\test.bmp"));

            report.xrPictureBox1.ImageSource = new ImageSource(pictureBox1.Image);
            // report.xrPictureBox2.ImageSource = new ImageSource(pictureBox1.Image);
            report.Name = "GAZ - Etiket";
            PdfExportOptions pdfOptions = report.ExportOptions.Pdf;
            report.PrintDialog();

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();

        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            About f_about = new About();
            f_about.ShowDialog();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            QRCodeDecoder decoder = new QRCodeDecoder();
            XtraReport1 report = new XtraReport1();
            //report.PrintingSystem.ShowMarginsWarning = false;
            //report.xrPictureBox1.ImageSource = new ImageSource(new Bitmap("C:\\test.bmp"));

            report.xrPictureBox1.ImageSource = new ImageSource(pictureBox1.Image);
            // report.xrPictureBox2.ImageSource = new ImageSource(pictureBox1.Image);
            report.Name = "GAZ - Etiket";
            PdfExportOptions pdfOptions = report.ExportOptions.Pdf;
            report.ShowPreview();
        }
    }
}

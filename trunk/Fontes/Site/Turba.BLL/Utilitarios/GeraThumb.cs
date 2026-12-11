using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Turba.BLL.Utilitarios
{
    public class GeraThumb
    {
        public GeraThumb()
        { }

        public byte[] GerarThumbsDaImagem(System.Drawing.Image fullImage, int width, int height)
        {
            Size novoTamanhoImagem = new Size(width, height);

            MemoryStream memoryStream = new MemoryStream();

            //System.Drawing.Image thumbsImage = new Bitmap(novoTamanhoImagem.Width, novoTamanhoImagem.Height, fullImage.PixelFormat);
            System.Drawing.Image thumbsImage = new Bitmap(novoTamanhoImagem.Width, novoTamanhoImagem.Height);
            Graphics grfx = Graphics.FromImage(thumbsImage);

            grfx.CompositingQuality = CompositingQuality.HighSpeed;
            grfx.SmoothingMode = SmoothingMode.HighSpeed;
            grfx.InterpolationMode = InterpolationMode.HighQualityBicubic;

            grfx.DrawImage(fullImage, -1, -1, novoTamanhoImagem.Width + 1, novoTamanhoImagem.Height + 1);
            grfx.Save();

            //System.Drawing.Image thumbsImage = fullImage.GetThumbnailImage(novoTamanhoImagem.Width, novoTamanhoImagem.Height, null, IntPtr.Zero);
            thumbsImage.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);

            grfx.Dispose();

            thumbsImage.Dispose();
            thumbsImage = null;

            byte[] byteData = memoryStream.ToArray();
            memoryStream.Close();
            memoryStream.Dispose();
            memoryStream = null;

            return byteData;
        }

        public static void GerarThumbDaImagem(string imagemEntrada, string imagemSaida, int largura, int altura)
        {
            FileInfo infoImagemEntrada = new FileInfo(imagemEntrada);
            byte[] byteArray;
            byteArray = new Utilitarios.GeraThumb().GerarThumbsDaImagem(Image.FromFile(imagemEntrada), largura, altura);

            MemoryStream memStream = new MemoryStream();
            memStream.Write(byteArray, 0, byteArray.Length);
            Bitmap bitmap = new Bitmap(memStream);
            bitmap.Save(imagemSaida, ImageFormat.Jpeg);
            memStream.Flush();
            memStream.Close();
            memStream.Dispose();
            bitmap.Dispose();
        }

        public static void GerarCropDaImagem(string arquivoOriginal, string arquivoDestino, int larguraDestino, int alturaDestino, int posX1, int posY1, int posX2, int posY2, int alturaBaseCrop)
        {
            if (larguraDestino / alturaDestino != (posX2 - posX1) / (posY2 - posY1))
                throw new Exception("Proporções de origem e de destino são diferentes.");
            if(!System.IO.File.Exists(arquivoOriginal))
                throw new Exception("Arquivo original \"" + arquivoOriginal + "\" não existe.");

            Bitmap imagemOrigem = new Bitmap(arquivoOriginal);

            decimal fatorImagem = (imagemOrigem.Height / (decimal)alturaBaseCrop);
            Bitmap imagemNova = new Bitmap(larguraDestino, alturaDestino);

            posX1 = (int)(posX1 * fatorImagem);
            posY1 = (int)(posY1 * fatorImagem);
            posX2 = (int)(posX2 * fatorImagem);
            posY2 = (int)(posY2 * fatorImagem);

            Graphics graphicsNova = Graphics.FromImage(imagemNova);
            graphicsNova.DrawImage(imagemOrigem, new Rectangle(0, 0, imagemNova.Width, imagemNova.Height), new Rectangle(posX1, posY1, posX2 - posX1, posY2 - posY1), GraphicsUnit.Pixel);
            graphicsNova.Flush();

            imagemNova.Save(arquivoDestino);

            graphicsNova.Dispose();
            imagemOrigem.Dispose();
            imagemNova.Dispose();
        }

        public static void GerarImagemTamanhoMaximo(string pathImagem, int tamanho, int altura)
        {
            Bitmap imagemOriginal = new Bitmap(pathImagem);

            int tamanhoNovo = imagemOriginal.Width;
            int alturaNovo = imagemOriginal.Height;

            if (tamanhoNovo > tamanho)
            {
                alturaNovo = (int)(alturaNovo * tamanho / (decimal)tamanhoNovo);
                tamanhoNovo = tamanho;
            }
            if (alturaNovo > altura)
            {
                tamanhoNovo = (int)(tamanhoNovo * altura / (decimal)alturaNovo);
                alturaNovo = altura;
            }

            Bitmap imagemNovo = new Bitmap(tamanhoNovo, alturaNovo);
            Graphics g = Graphics.FromImage(imagemNovo);
            g.DrawImage(imagemOriginal, new Rectangle(0, 0, tamanhoNovo, alturaNovo), new Rectangle(0, 0, imagemOriginal.Width, imagemOriginal.Height), GraphicsUnit.Pixel);

            imagemOriginal.Dispose();

            imagemNovo.Save(pathImagem, ImageCodecInfo.GetImageEncoders().Where(p=>p.MimeType == "image/jpeg").First(), new EncoderParameters() { Param = new EncoderParameter[] { new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 75L ) } });
            imagemNovo.Dispose();
        }
    }
}

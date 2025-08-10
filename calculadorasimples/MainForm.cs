/*
 * Criado por SharpDevelop.
 * Usuário: aluno
 * Data: 11/03/2025
 * Hora: 21:31
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace calculadorasimples
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void TextBox1TextChanged(object sender, EventArgs e)
		{
	
		}
		void Label1Click(object sender, EventArgs e)
		{
	
		}
		void TextBox3TextChanged(object sender, EventArgs e)
		{
	
		}
		
		void Button1Click(object sender, EventArgs e)
{
    double n1, n2, Soma;

    //Processamento
    n1 = double.Parse(textBox1.Text);
    n2 = double.Parse(textBox2.Text);

    //Resultado
    Soma = n1 + n2;
    //Exibir resultado
    textBox3.Text = Soma.ToString();
}
		
		void Button2Click(object sender, EventArgs e)
{
    double n1;
    double n2;
    double Diferenca;

    //Processamento
    n1 = double.Parse(textBox1.Text);
    n2 = double.Parse(textBox2.Text);

    //Resultado
    Diferenca = n1 - n2;

    //Exibir Resultado
    textBox3.Text = Diferenca.ToString();
}
		
		void Button3Click(object sender, EventArgs e)
		{
			double n1;
            double n2;
            double Produto;       
         //Processamento
            	n1 = double.Parse(textBox1.Text);
            	n2 = double.Parse(textBox2.Text);
            	//Resultado
            	Produto = n1 * n2;
            	//Exibir Resultado
            	textBox3.Text = Produto.ToString();
		}
		
		void Button4Click(object sender, EventArgs e)
		{
          double n1;
          double n2;
          double Quociente;
         //Processamento
         n1 = double.Parse(textBox1.Text);
          n2 = double.Parse(textBox2.Text);
          //Resultado
          Quociente = n1/n2;
          //Exibir Resultado
          	textBox3.Text= Quociente.ToString();
		}
}
}

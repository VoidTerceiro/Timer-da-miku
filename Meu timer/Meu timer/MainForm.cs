/*
 * Created by SharpDevelop.
 * User: gusta
 * Date: 20/08/2025
 * Time: 03:16
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Meu_timer
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		    int tempo  = 0;
			int minuto = 0;
			int segundo = 0;
		public MainForm()
		{

			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{
			tempo = Convert.ToInt16(textBox1.Text);
			if (tempo >= 60) {
				minuto = tempo / 60;
				segundo = tempo % 60;
				
			}else{
				minuto = 0;
				segundo = tempo;
			
			}
			label2.Text = "0" + minuto + ":" + segundo;
			timer1.Enabled = true;
		}
		void Timer1Tick(object sender, EventArgs e)
		{
			segundo--;
			if (minuto > 0) {
				if (segundo < 0) {
					segundo = 59;
					minuto--;
				}
			}
			label2.Text = "0" + minuto + ":" + segundo;
			if (minuto==0 && segundo==0) {
				timer1.Enabled = false;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Exercise1
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void btnCalcul_Click(object sender, RoutedEventArgs e)
        {
            int noteLab = 0;
            int noteMiSess = 0;
            int noteFin = 0;

            noteLab = Convert.ToInt32(tbxLab.Text);
            noteMiSess = Convert.ToInt32(tbxMiSess.Text);
            noteFin= Convert.ToInt32(tbxFin.Text);
             
            double noteLabPond = (noteLab*20/100);
            double noteMiSessPond= (noteMiSess*30/100);
            double noteFinPond= (noteFin*50/100);

            double noteFinal = (noteLabPond+noteMiSessPond+noteFinPond);

            tblNote.Text = "La note finale de l'étudiant est : "+noteFinal+"%";
        }
    }
}

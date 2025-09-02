namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Calculation(object sender, EventArgs e)
        {
            try
            {

                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasoline = Convert.ToDouble(txt_gasoline.Text);

                string message = "";

                if ( etanol <= (gasoline * 0.7) )
                {
                    message = "Etanol pays off more!";
                }
                else
                {
                    message = "Gasoline pays off more!";
                }

                DisplayAlert("Calculated", message, "OK");

            } catch (Exception ex)
            {
                DisplayAlert("Ops", ex.Message, "Close");
            }

        } //Fecha metodo
    } // Fecha Class
} // Fecha  namespace

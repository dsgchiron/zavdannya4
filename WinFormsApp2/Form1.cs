using OlympicApp;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CountryBox.Text))
            {
                MessageBox.Show("Будь ласка, введіть назву країни!");
                return; 
            }

            int athletes = 0, gold = 0, silver = 0, bronze = 0;
            int.TryParse(AthletesBox.Text, out athletes);
            int.TryParse(GoldBox.Text, out gold);
            int.TryParse(SilverBox.Text, out silver);
            int.TryParse(BronzeBox.Text, out bronze);

            CountryMedal newCountry;

            if (gold == 0 && silver == 0 && bronze == 0 && athletes == 0)
            {
                newCountry = new CountryMedal(CountryBox.Text);
            }
            else if (gold == 0 && silver == 0 && bronze == 0)
            {
                newCountry = new CountryMedal(CountryBox.Text, athletes);
            }
            else
            {
                newCountry = new CountryMedal(CountryBox.Text, athletes, gold, silver, bronze);
            }

            ResultBox.Text += newCountry.GetInformation();

            CountryBox.Clear();
            AthletesBox.Clear();
            GoldBox.Clear();
            SilverBox.Clear();
            BronzeBox.Clear();
        }
    }
}

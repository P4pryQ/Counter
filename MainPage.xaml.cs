namespace Counter
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            setCounter(count);
        }
        private void MinusClicked(object sender, EventArgs e)
        {
            count--;
            setCounter(count);
        }

        private void PlusClicked(object sender, EventArgs e)
        {
            count++;
            setCounter(count);
        }

        private void setCounter(int count)
        {
            CounterBtn.Text = $"{count}";
        }
    }

}

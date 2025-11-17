namespace EventPlayground
{
    public class Events
    {
        public delegate void ColorChangedEventHandler(object sender, ColorEventArgs e);
        public delegate void TextChangedEventHandler(object sender, EventArgs e);
    }
}

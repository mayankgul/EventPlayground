namespace EventPlayground
{
    public class ColorEventArgs : EventArgs
    {
        public Color SelectedColor { get; }

        public ColorEventArgs(Color colorName)
        {
            SelectedColor = colorName;
        }
    }
}

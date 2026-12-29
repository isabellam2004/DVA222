using Cairo;
using Gtk;

namespace PRO1
{
    public class Gridget : DrawingArea  // Class that creates a widget that is a grid
    {
        int Rows;
        int Columns;
        int CellSize;
        Gdk.RGBA BackgroundColor;
        Gdk.RGBA GridColor;

        public Gridget(int rows, int columns, int cellsize, Gdk.RGBA backgroundcolor, Gdk.RGBA gridcolor)
        {
            this.Rows = rows;
            this.Columns = columns;
            this.CellSize = cellsize;
            this.BackgroundColor = backgroundcolor;
            this.GridColor = gridcolor;

            int width = Columns*CellSize;
            int height = Rows*CellSize;
            SetSizeRequest(width, height);      // Requests widget size
        }
        protected override bool OnDrawn(Context cr) // Overrides OnDrawn
        {
            DrawBackground(cr);

            return true;
        }
        private void DrawBackground(Context cr)   //Draws the background with specified background color
        {
            cr.SetSourceRGBA(BackgroundColor.Red, BackgroundColor.Green, BackgroundColor.Blue, BackgroundColor.Alpha);
            cr.Paint();

        }
        private void DrawGrid()
        {
            throw new NotImplementedException();
        }
    }











}
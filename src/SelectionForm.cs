using System;
using System.Drawing;
using System.Windows.Forms;
using SharpBrowser.Utils;

namespace SharpBrowser;

public partial class SelectionForm : Form
{
    private Point startPoint;
    private Rectangle selectionRect;
    private bool isSelecting;

    public SelectionForm()
    {
        InitializeComponent();

        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.TopMost = true;
        this.ShowInTaskbar = false;
        this.DoubleBuffered = true;

        this.BackColor = Color.Black;
        this.Opacity = 0.5;

        this.Cursor = Cursors.Cross;
    }
    
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        Win32.SetWindowDisplayAffinity(
            this.Handle,
            Win32.WindowDisplayAffinity.WDA_EXCLUDEFROMCAPTURE
        );
    }
    
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            startPoint = e.Location;
            selectionRect = new Rectangle(e.Location, Size.Empty);
            isSelecting = true;
            Invalidate();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (isSelecting)
        {
            selectionRect = new Rectangle(
                Math.Min(e.X, startPoint.X),
                Math.Min(e.Y, startPoint.Y),
                Math.Abs(e.X - startPoint.X),
                Math.Abs(e.Y - startPoint.Y)
            );
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (isSelecting)
        {
            isSelecting = false;

            if (selectionRect.Width > 0 && selectionRect.Height > 0)
                CaptureSelection(selectionRect);

            this.Close();
        }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (isSelecting)
        {
            using var pen = new Pen(Color.White, 2);
            pen.DashPattern = new float[] { 4, 2 };

            e.Graphics.DrawRectangle(pen, selectionRect);
        }
    }
    private void CaptureSelection(Rectangle rect)
    {
        using var bmp = new Bitmap(rect.Width, rect.Height);
        using var g = Graphics.FromImage(bmp);

        g.CopyFromScreen(rect.Location, Point.Empty, rect.Size);

        Clipboard.SetImage(bmp);
    }
}
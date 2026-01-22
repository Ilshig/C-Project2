using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/*
 * Студент: Ивана Стефанова Тасева
 * Факултетен номер: F98667
 * Описание: Windows Forms рисувателно приложение с многоезичен интерфейс,
 * множество инструменти за рисуване и меню система
 */

namespace Drawing
{
    /// <summary>
    /// Главна форма на рисувателното приложение
    /// Предоставя функционалност за рисуване, избор на цветове, инструменти и многоезичност
    /// </summary>
    public partial class Form1 : Form
    {
        #region Полета и свойства

        // Последна позиция на мишката при рисуване
        private Point lastPoint = Point.Empty;

        // Флаг дали мишката е натисната
        private bool isMouseDown = false;

        // Текущ цвят на четката
        private Color currentColor = Color.Black;

        // Дебелина на четката
        private float penWidth = 2f;

        // Текущ инструмент за рисуване
        private DrawingTool currentTool = DrawingTool.Pen;

        // Текущ език на интерфейса
        private string currentLanguage = "bg";

        // Речник за многоезичност
        private Dictionary<string, Dictionary<string, string>> translations;

        // Начална точка за рисуване на фигури
        private Point shapeStartPoint = Point.Empty;

        // Временен bitmap за preview на фигури
        private Bitmap tempBitmap = null;

        // Стек за undo функционалност
        private Stack<Bitmap> undoStack = new Stack<Bitmap>();

        #endregion

        #region Енумерации

        /// <summary>
        /// Енумерация на наличните инструменти за рисуване
        /// Демонстрира използването на enum тип данни
        /// </summary>
        public enum DrawingTool
        {
            Pen,        // Молив - свободно рисуване
            Eraser,     // Гума - изтриване
            Line,       // Линия
            Rectangle,  // Правоъгълник
            Ellipse,    // Елипса
            Fill        // Запълване с цвят
        }

        #endregion

        #region Конструктор

        /// <summary>
        /// Конструктор на формата
        /// Инициализира компонентите и настройва началните параметри
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // Инициализация на преводите
            InitializeTranslations();

            // Прилагане на български език по подразбиране
            ApplyLanguage("bg");

            // Задаване на начален цвят на фона на PictureBox
            pictureBox1.BackColor = Color.White;
        }

        #endregion

        #region Многоезичност

        /// <summary>
        /// Инициализира речника с преводи на български и английски език
        /// Използва Dictionary<string, Dictionary<string, string>> за двустепенно съхранение
        /// </summary>
        private void InitializeTranslations()
        {
            translations = new Dictionary<string, Dictionary<string, string>>
            {
                ["bg"] = new Dictionary<string, string>
                {
                    ["title"] = "Рисувателно приложение - Ивана Стефанова Тасева - ФН: F98667",
                    ["file"] = "Файл",
                    ["edit"] = "Редактиране",
                    ["tools"] = "Инструменти",
                    ["language"] = "Език",
                    ["help"] = "Помощ",
                    ["new"] = "Ново",
                    ["save"] = "Запази",
                    ["exit"] = "Изход",
                    ["clear"] = "Изчисти",
                    ["undo"] = "Назад",
                    ["color"] = "Цвят",
                    ["penwidth"] = "Дебелина",
                    ["pen"] = "Молив",
                    ["eraser"] = "Гума",
                    ["line"] = "Линия",
                    ["rectangle"] = "Правоъгълник",
                    ["ellipse"] = "Елипса",
                    ["fill"] = "Запълване",
                    ["bulgarian"] = "Български",
                    ["english"] = "English",
                    ["about"] = "За програмата",
                    ["bgcolor"] = "Цвят на фона"
                },
                ["en"] = new Dictionary<string, string>
                {
                    ["title"] = "Drawing Application - Ivana Stefanova Taseva - FN: F98667",
                    ["file"] = "File",
                    ["edit"] = "Edit",
                    ["tools"] = "Tools",
                    ["language"] = "Language",
                    ["help"] = "Help",
                    ["new"] = "New",
                    ["save"] = "Save",
                    ["exit"] = "Exit",
                    ["clear"] = "Clear",
                    ["undo"] = "Undo",
                    ["color"] = "Color",
                    ["penwidth"] = "Pen Width",
                    ["pen"] = "Pen",
                    ["eraser"] = "Eraser",
                    ["line"] = "Line",
                    ["rectangle"] = "Rectangle",
                    ["ellipse"] = "Ellipse",
                    ["fill"] = "Fill",
                    ["bulgarian"] = "Български",
                    ["english"] = "English",
                    ["about"] = "About",
                    ["bgcolor"] = "Background Color"
                }
            };
        }

        /// <summary>
        /// Прилага избрания език към всички контроли на формата
        /// </summary>
        /// <param name="lang">Код на езика (bg или en)</param>
        private void ApplyLanguage(string lang)
        {
            currentLanguage = lang;
            var t = translations[lang];

            // Обновяване на заглавието на формата
            this.Text = t["title"];

            // Обновяване на бутоните
            btnClear.Text = t["clear"];
            btnExit.Text = t["exit"];

            // Обновяване на менюто
            UpdateMenuLanguage(t);
        }

        /// <summary>
        /// Обновява текстовете в менюто според избрания език
        /// </summary>
        private void UpdateMenuLanguage(Dictionary<string, string> t)
        {
            // Този метод ще се извика от ApplyLanguage
            // Реалната имплементация е в Designer частта
        }

        #endregion

        #region Рисуване - Основни методи

        /// <summary>
        /// Обработва кликването върху PictureBox
        /// </summary>
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Този метод е добавен за да избегнем грешката при компилация
        }

        /// <summary>
        /// Обработва натискането на мишката в PictureBox
        /// Запазва началната точка за рисуване
        /// </summary>
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            // Запазване на undo състояние преди да започне рисуването
            SaveUndoState();

            // Запазване на последната точка
            lastPoint = e.Location;
            isMouseDown = true;

            // За фигури запазваме началната точка
            if (currentTool == DrawingTool.Line ||
                currentTool == DrawingTool.Rectangle ||
                currentTool == DrawingTool.Ellipse)
            {
                shapeStartPoint = e.Location;

                // Създаване на временен bitmap за preview
                if (pictureBox1.Image != null)
                {
                    tempBitmap = new Bitmap(pictureBox1.Image);
                }
            }

            // За инструмент Fill - запълваме при клик
            if (currentTool == DrawingTool.Fill)
            {
                FillArea(e.Location);
            }
        }

        /// <summary>
        /// Обработва движението на мишката в PictureBox
        /// Извършва рисуването според избрания инструмент
        /// Демонстрира използването на Graphics класа и GDI+ методи
        /// </summary>
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            // Рисуване само ако мишката е натисната
            if (isMouseDown == true)
            {
                if (lastPoint != null)
                {
                    // Създаване на bitmap ако не съществува
                    if (pictureBox1.Image == null)
                    {
                        Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(pictureBox1.BackColor);
                        }
                        pictureBox1.Image = bmp;
                    }

                    // Рисуване според избрания инструмент
                    switch (currentTool)
                    {
                        case DrawingTool.Pen:
                            DrawLine(lastPoint, e.Location, currentColor, penWidth);
                            break;

                        case DrawingTool.Eraser:
                            DrawLine(lastPoint, e.Location, pictureBox1.BackColor, penWidth * 2);
                            break;

                        case DrawingTool.Line:
                        case DrawingTool.Rectangle:
                        case DrawingTool.Ellipse:
                            // Preview на фигурата при движение
                            DrawShapePreview(shapeStartPoint, e.Location);
                            break;
                    }

                    // Презареждане на изображението
                    pictureBox1.Invalidate();

                    // Обновяване на последната точка
                    lastPoint = e.Location;
                }
            }
        }

        /// <summary>
        /// Обработва освобождаването на мишката
        /// Финализира рисуването на фигури
        /// </summary>
        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                // Финализиране на фигури
                if (currentTool == DrawingTool.Line ||
                    currentTool == DrawingTool.Rectangle ||
                    currentTool == DrawingTool.Ellipse)
                {
                    DrawShapeFinal(shapeStartPoint, e.Location);
                }
            }

            isMouseDown = false;
            lastPoint = Point.Empty;

            // Почистване на временния bitmap
            if (tempBitmap != null)
            {
                tempBitmap.Dispose();
                tempBitmap = null;
            }
        }

        #endregion

        #region Помощни методи за рисуване

        /// <summary>
        /// Запазва текущото състояние на изображението за undo функционалност
        /// </summary>
        private void SaveUndoState()
        {
            if (pictureBox1.Image != null)
            {
                undoStack.Push(new Bitmap((Bitmap)pictureBox1.Image));

                // Ограничаване на размера на стека (последни 10 действия)
                if (undoStack.Count > 10)
                {
                    // Изтриване на най-стария елемент
                    var tempStack = new Stack<Bitmap>();
                    while (undoStack.Count > 1) // Оставяме 9
                    {
                        tempStack.Push(undoStack.Pop());
                    }
                    undoStack.Clear();
                    while (tempStack.Count > 0)
                    {
                        undoStack.Push(tempStack.Pop());
                    }
                }
            }
        }

        /// <summary>
        /// Рисува линия между две точки
        /// </summary>
        /// <param name="start">Начална точка</param>
        /// <param name="end">Крайна точка</param>
        /// <param name="color">Цвят на линията</param>
        /// <param name="width">Дебелина на линията</param>
        private void DrawLine(Point start, Point end, Color color, float width)
        {
            using (Graphics g = Graphics.FromImage(pictureBox1.Image))
            {
                // Настройка за изглаждане (anti-aliasing)
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Създаване на Pen обект
                using (Pen pen = new Pen(color, width))
                {
                    // Рисуване на линия
                    g.DrawLine(pen, start, end);
                }
            }
        }

        /// <summary>
        /// Показва preview на фигурата при движение на мишката
        /// </summary>
        private void DrawShapePreview(Point start, Point current)
        {
            if (tempBitmap != null)
            {
                // Възстановяване на оригиналното изображение
                pictureBox1.Image = new Bitmap(tempBitmap);
            }

            // Рисуване на preview
            using (Graphics g = Graphics.FromImage(pictureBox1.Image))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen pen = new Pen(currentColor, penWidth))
                {
                    switch (currentTool)
                    {
                        case DrawingTool.Line:
                            g.DrawLine(pen, start, current);
                            break;

                        case DrawingTool.Rectangle:
                            Rectangle rect = GetRectangle(start, current);
                            g.DrawRectangle(pen, rect);
                            break;

                        case DrawingTool.Ellipse:
                            Rectangle ellipseRect = GetRectangle(start, current);
                            g.DrawEllipse(pen, ellipseRect);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Рисува финалната фигура
        /// </summary>
        private void DrawShapeFinal(Point start, Point end)
        {
            using (Graphics g = Graphics.FromImage(pictureBox1.Image))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen pen = new Pen(currentColor, penWidth))
                {
                    switch (currentTool)
                    {
                        case DrawingTool.Line:
                            g.DrawLine(pen, start, end);
                            break;

                        case DrawingTool.Rectangle:
                            Rectangle rect = GetRectangle(start, end);
                            g.DrawRectangle(pen, rect);
                            break;

                        case DrawingTool.Ellipse:
                            Rectangle ellipseRect = GetRectangle(start, end);
                            g.DrawEllipse(pen, ellipseRect);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Изчислява правоъгълник от две точки
        /// Използва се за рисуване на фигури
        /// </summary>
        private Rectangle GetRectangle(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int width = Math.Abs(p1.X - p2.X);
            int height = Math.Abs(p1.Y - p2.Y);

            return new Rectangle(x, y, width, height);
        }

        /// <summary>
        /// Запълва област с цвят (Flood Fill алгоритъм)
        /// Демонстрира използването на Stack и рекурсивно мислене
        /// </summary>
        private void FillArea(Point location)
        {
            if (pictureBox1.Image == null) return;

            Bitmap bmp = (Bitmap)pictureBox1.Image;
            Color targetColor = bmp.GetPixel(location.X, location.Y);

            // Ако цветът е същият, не правим нищо
            if (targetColor.ToArgb() == currentColor.ToArgb())
                return;

            // Използване на Stack за итеративен flood fill
            Stack<Point> pixels = new Stack<Point>();
            pixels.Push(location);

            while (pixels.Count > 0)
            {
                Point temp = pixels.Pop();
                int x = temp.X;
                int y = temp.Y;

                if (x < 0 || x >= bmp.Width || y < 0 || y >= bmp.Height)
                    continue;

                if (bmp.GetPixel(x, y).ToArgb() != targetColor.ToArgb())
                    continue;

                bmp.SetPixel(x, y, currentColor);

                // Добавяне на съседните пиксели
                pixels.Push(new Point(x + 1, y));
                pixels.Push(new Point(x - 1, y));
                pixels.Push(new Point(x, y + 1));
                pixels.Push(new Point(x, y - 1));
            }

            pictureBox1.Invalidate();
        }

        #endregion

        #region Undo функционалност

        /// <summary>
        /// Обработва undo командата от менюто
        /// </summary>
        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UndoLastAction();
        }

        /// <summary>
        /// Отменя последното действие
        /// </summary>
        private void UndoLastAction()
        {
            if (undoStack.Count > 0)
            {
                // Възстановяване на предишното състояние
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                }
                pictureBox1.Image = new Bitmap(undoStack.Pop());
                pictureBox1.Invalidate();

                // Обновяване на статуса
                UpdateUndoStatus();
            }
            else
            {
                MessageBox.Show(
                    currentLanguage == "bg" ? "Няма повече действия за отмяна!" : "No more actions to undo!",
                    currentLanguage == "bg" ? "Информация" : "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Обновява статуса за undo
        /// </summary>
        private void UpdateUndoStatus()
        {
            // Може да се добави информация в статус бара
            if (currentLanguage == "bg")
            {
                toolStripStatusLabel2.Text = $"Действия за отмяна: {undoStack.Count} | Текущ инструмент: {GetToolName(currentTool)}";
            }
            else
            {
                toolStripStatusLabel2.Text = $"Undo actions: {undoStack.Count} | Current tool: {GetToolName(currentTool)}";
            }
        }

        /// <summary>
        /// Връща името на инструмента на текущия език
        /// </summary>
        private string GetToolName(DrawingTool tool)
        {
            if (currentLanguage == "bg")
            {
                switch (tool)
                {
                    case DrawingTool.Pen: return "Молив";
                    case DrawingTool.Eraser: return "Гума";
                    case DrawingTool.Line: return "Линия";
                    case DrawingTool.Rectangle: return "Правоъгълник";
                    case DrawingTool.Ellipse: return "Елипса";
                    case DrawingTool.Fill: return "Запълване";
                    default: return "Молив";
                }
            }
            else
            {
                switch (tool)
                {
                    case DrawingTool.Pen: return "Pen";
                    case DrawingTool.Eraser: return "Eraser";
                    case DrawingTool.Line: return "Line";
                    case DrawingTool.Rectangle: return "Rectangle";
                    case DrawingTool.Ellipse: return "Ellipse";
                    case DrawingTool.Fill: return "Fill";
                    default: return "Pen";
                }
            }
        }

        #endregion

        #region Методи за промяна на настройки

        /// <summary>
        /// Променя текущия цвят на рисуване
        /// </summary>
        public void ChangeColor()
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    currentColor = colorDialog.Color;
                    panelColorPreview.BackColor = currentColor;
                }
            }
        }

        /// <summary>
        /// Променя цвета на фона
        /// </summary>
        public void ChangeBackgroundColor()
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.BackColor = colorDialog.Color;

                    // Ако има изображение, обновяваме фона
                    if (pictureBox1.Image != null)
                    {
                        Bitmap bmp = new Bitmap(pictureBox1.Image);
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            // Може да се добави код за обновяване на фона
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Променя дебелината на четката
        /// </summary>
        public void ChangePenWidth(float width)
        {
            penWidth = width;
        }

        /// <summary>
        /// Променя текущия инструмент за рисуване
        /// </summary>
        public void ChangeTool(DrawingTool tool)
        {
            currentTool = tool;
            UpdateToolLabel();
        }

        #endregion

        #region Обработчици на бутони

        /// <summary>
        /// Затваря приложението
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            // Потвърждение преди изход
            DialogResult result = MessageBox.Show(
                currentLanguage == "bg" ? "Сигурни ли сте, че искате да излезете?" : "Are you sure you want to exit?",
                currentLanguage == "bg" ? "Изход" : "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        /// <summary>
        /// Изчиства цялото платно
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                // Запазване на текущото състояние преди изчистване
                SaveUndoState();

                // Освобождаване на ресурсите
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;

                // Пререндиране
                Invalidate();
            }
        }

        #endregion

        #region Методи за файлови операции

        /// <summary>
        /// Създава ново платно
        /// </summary>
        public void NewDrawing()
        {
            btnClear_Click(null, null);
        }

        /// <summary>
        /// Запазва рисунката като файл
        /// Демонстрира работа със SaveFileDialog и файлови операции
        /// </summary>
        public void SaveDrawing()
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show(
                    currentLanguage == "bg" ? "Няма какво да се запази!" : "Nothing to save!",
                    currentLanguage == "bg" ? "Грешка" : "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";
                saveDialog.Title = currentLanguage == "bg" ? "Запази рисунка" : "Save Drawing";
                saveDialog.FileName = "drawing";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Определяне на формата според избраното разширение
                        ImageFormat format = ImageFormat.Png;
                        string extension = System.IO.Path.GetExtension(saveDialog.FileName).ToLower();

                        switch (extension)
                        {
                            case ".jpg":
                            case ".jpeg":
                                format = ImageFormat.Jpeg;
                                break;
                            case ".bmp":
                                format = ImageFormat.Bmp;
                                break;
                        }

                        // Запазване на изображението
                        pictureBox1.Image.Save(saveDialog.FileName, format);

                        MessageBox.Show(
                            currentLanguage == "bg" ? "Рисунката е запазена успешно!" : "Drawing saved successfully!",
                            currentLanguage == "bg" ? "Успех" : "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            currentLanguage == "bg" ? "Грешка при запазване: " + ex.Message : "Error saving: " + ex.Message,
                            currentLanguage == "bg" ? "Грешка" : "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        #endregion

        #region Обновяване на UI елементи

        /// <summary>
        /// Обновява етикета с текущия инструмент
        /// </summary>
        private void UpdateToolLabel()
        {
            string toolName = GetToolName(currentTool);

            if (currentLanguage == "bg")
            {
                lblCurrentTool.Text = "Текущ инструмент: " + toolName;
            }
            else
            {
                lblCurrentTool.Text = "Current Tool: " + toolName;
            }

            UpdateUndoStatus();
        }

        #endregion
    }
}
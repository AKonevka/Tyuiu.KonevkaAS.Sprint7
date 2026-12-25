using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.KonevkaAS.Sprint7.Project.V4.Lib;
namespace Tyuiu.KonevkaAS.Sprint7.Project.V4
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string[,] booksMatrix = new string[0, 0];
        string[,] readersMatrix = new string[0, 0];
        public FormMain()
        {
            InitializeComponent();
        }
        // Вывод двумерного массива в любую таблицу DataGridView
        private void ShowMatrixInGrid(DataGridView grid, string[,] matrix, string[] headers)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            int rows = matrix.GetLength(0);
            int cols = headers.Length;

            grid.ColumnCount = cols;
            for (int c = 0; c < cols; c++)
            {
                grid.Columns[c].Name = headers[c];
            }

            for (int r = 0; r < rows; r++)
            {
                string[] rowData = new string[cols];
                for (int c = 0; c < cols; c++)
                {
                    if (c < matrix.GetLength(1))
                    {
                        rowData[c] = matrix[r, c];
                    }
                }
                grid.Rows.Add(rowData);
            }
        }

        private string[,] ReadMatrixFromGrid(DataGridView grid)
        {
            int rows = grid.Rows.Count;
            int cols = grid.Columns.Count;
            string[,] matrix = new string[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (grid.Rows[r].Cells[c].Value != null)
                    {
                        matrix[r, c] = grid.Rows[r].Cells[c].Value.ToString();
                    }
                    else
                    {
                        matrix[r, c] = "";
                    }
                }
            }
            return matrix;
        }
        private void UpdateBooksView()
        {
            if (booksMatrix.GetLength(0) == 0) return;

            // 1. Фильтруем по тексту и галочке "Только новые"
            string[,] result = ds.FilterBooks(booksMatrix, textBoxSearchBook_KAS.Text, checkBoxOnlyNew_KAS.Checked);

            // 2. Сортируем в зависимости от выбранного пункта в списке
            int sortIndex = comboBoxSortBooks_KAS.SelectedIndex;
            if (sortIndex == 1) result = ds.SortBooksByNumericColumn(result, 3, true);  // Год (возр.)
            if (sortIndex == 2) result = ds.SortBooksByNumericColumn(result, 3, false); // Год (убыв.)
            if (sortIndex == 3) result = ds.SortBooksByNumericColumn(result, 4, true);  // Цена (возр.)
            if (sortIndex == 4) result = ds.SortBooksByNumericColumn(result, 4, false); // Цена (убыв.)

            string[] headers = { "ID", "Автор", "Название", "Год издания", "Цена", "Новое издание", "Аннотация" };
            ShowMatrixInGrid(dataGridViewBooks_KAS, result, headers);
        }
        private void UpdateReadersView()
        {
            if (readersMatrix.GetLength(0) == 0) return;

            string[,] result = ds.FilterReaders(readersMatrix, textBoxSearchReader_KAS.Text, checkBoxActiveLoans_KAS.Checked);
            string[] headers = { "Номер билета", "ФИО", "Адрес", "Телефон", "ID книги", "Дата выдачи", "Дата сдачи" };
            ShowMatrixInGrid(dataGridViewReaders_KAS, result, headers);
        }

        private void UpdateStatisticsAndChart()
        {
            if (booksMatrix.GetLength(0) == 0) return;

            // 1. Заполняем текстовые показатели из библиотеки DataService
            labelValueTotalBooks_KAS.Text = ds.GetBooksCount(booksMatrix).ToString() + " шт.";
            labelValueTotalCost_KAS.Text = ds.GetTotalCost(booksMatrix).ToString() + " руб.";
            labelValueAvgPrice_KAS.Text = ds.GetAveragePrice(booksMatrix).ToString() + " руб.";
            labelValueMinMaxPrice_KAS.Text = ds.GetMinPrice(booksMatrix) + " / " + ds.GetMaxPrice(booksMatrix) + " руб.";
            labelValueNewCount_KAS.Text = ds.GetNewEditionsCount(booksMatrix).ToString() + " шт.";

            // 2. Очищаем старый график и настраиваем новый
            chartBooksStats_KAS.Series.Clear();
            chartBooksStats_KAS.Titles.Clear();
            chartBooksStats_KAS.Titles.Add("Стоимость книг в библиотечном фонде");

            // Настраиваем ось X
            chartBooksStats_KAS.ChartAreas[0].AxisX.Interval = 1;
            chartBooksStats_KAS.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartBooksStats_KAS.ChartAreas[0].AxisX.Minimum = double.NaN;
            chartBooksStats_KAS.ChartAreas[0].AxisX.Maximum = double.NaN;

            Series series = new Series("Цена (руб.)");
            series.ChartType = SeriesChartType.Column;
            series.IsXValueIndexed = true; // Строго ставит каждый столбец на своё место

            for (int r = 0; r < booksMatrix.GetLength(0); r++)
            {
                string bookTitle = booksMatrix[r, 2]; // Название книги
                double.TryParse(booksMatrix[r, 4].Replace('.', ','), out double price); // Цена
                series.Points.AddXY(bookTitle, price);
            }

            chartBooksStats_KAS.Series.Add(series);
            chartBooksStats_KAS.ChartAreas[0].RecalculateAxesScale(); // Пересчитываем масштаб осей под все 15 столбцов
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void файлToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void paneltop_KAS_Paint(object sender, PaintEventArgs e)
        {

        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxSummary_KAS_Enter(object sender, EventArgs e)
        {

        }

        private void labelTitleTotalCost_KAS_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItemOpenBooks_KAS_Click(object sender, EventArgs e)
        {
            if (openFileDialogLibrary_KAS.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialogLibrary_KAS.FileName;


                string[] allLines = File.ReadAllLines(path, System.Text.Encoding.UTF8);
                if (allLines.Length == 0 || !allLines[0].StartsWith("ID;Автор", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Выбран неверный файл!\nДля каталога книг требуется CSV-файл с заголовком:\nID;Автор;Название;ГодИздания;Цена;НовоеИздание;Аннотация",
                        "Ошибка формата файла",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return; // Прерываем загрузку
                }
                booksMatrix = ds.LoadFromCsv(path);

                string[] headers = { "ID", "Автор", "Название", "Год издания", "Цена", "Новое издание", "Аннотация" };
                ShowMatrixInGrid(dataGridViewBooks_KAS, booksMatrix, headers);

                tabControlLibrary_KAS.SelectedIndex = 0; // Открываем вкладку "Каталог книг"
            }
            UpdateStatisticsAndChart();
        }

        private void toolStripMenuItemOpenReaders_KAS_Click(object sender, EventArgs e)
        {
            if (openFileDialogLibrary_KAS.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialogLibrary_KAS.FileName;
                string[] allLines = File.ReadAllLines(path, System.Text.Encoding.UTF8);
                if (allLines.Length == 0 || !allLines[0].StartsWith("НомерБилета;ФИО", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Выбран неверный файл!\nДля списка читателей требуется CSV-файл с заголовком:\nНомерБилета;ФИО;Адрес;Телефон;IDКниги;ДатаВыдачи;ДатаСдачи",
                        "Ошибка формата файла",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return; // Прерываем загрузку
                }


                readersMatrix = ds.LoadFromCsv(path);

                string[] headers = { "Номер билета", "ФИО", "Адрес", "Телефон", "ID книги", "Дата выдачи", "Дата сдачи" };
                ShowMatrixInGrid(dataGridViewReaders_KAS, readersMatrix, headers);

                tabControlLibrary_KAS.SelectedIndex = 1; // Открываем вкладку "Читатели и выдача"
            }
        }
        private void toolStripMenuItemSave_KAS_Click(object sender, EventArgs e)
        {
            if (saveFileDialogLibrary_KAS.ShowDialog() == DialogResult.OK)
            {
                string savePath = saveFileDialogLibrary_KAS.FileName;

                if (tabControlLibrary_KAS.SelectedIndex == 1)
                {
                    readersMatrix = ReadMatrixFromGrid(dataGridViewReaders_KAS);
                    ds.SaveToCsv(savePath, readersMatrix, "НомерБилета;ФИО;Адрес;Телефон;IDКниги;ДатаВыдачи;ДатаСдачи");
                }
                else
                {
                    booksMatrix = ReadMatrixFromGrid(dataGridViewBooks_KAS);
                    ds.SaveToCsv(savePath, booksMatrix, "ID;Автор;Название;ГодИздания;Цена;НовоеИздание;Аннотация");
                }

                MessageBox.Show("Файл успешно сохранён!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripButtonLoad_KAS_Click(object sender, EventArgs e)
        {
            if (tabControlLibrary_KAS.SelectedIndex == 1)
            {
                toolStripMenuItemOpenReaders_KAS.PerformClick();
            }
            else
            {
                toolStripMenuItemOpenBooks_KAS.PerformClick();
            }
        }

        private void toolStripButtonSave_KAS_Click(object sender, EventArgs e)
        {
            toolStripMenuItemSave_KAS.PerformClick();
        }



        private void toolStripMenuItemAdd_KAS_Click(object sender, EventArgs e)
        {
            if (tabControlLibrary_KAS.SelectedIndex == 1) // Если открыта вкладка "Читатели"
            {
                // Если таблица ещё пустая (файл не загружали), создаём заголовки столбцов
                if (dataGridViewReaders_KAS.Columns.Count == 0)
                {
                    string[] headers = { "Номер билета", "ФИО", "Адрес", "Телефон", "ID книги", "Дата выдачи", "Дата сдачи" };
                    ShowMatrixInGrid(dataGridViewReaders_KAS, new string[0, 7], headers);
                }

                dataGridViewReaders_KAS.Rows.Add("1000", "Новый читатель", "Адрес", "+79000000000", "1", DateTime.Now.ToShortDateString(), "-");
                readersMatrix = ReadMatrixFromGrid(dataGridViewReaders_KAS);
            }
            else // Если открыта вкладка "Каталог книг"
            {
                if (dataGridViewBooks_KAS.Columns.Count == 0)
                {
                    string[] headers = { "ID", "Автор", "Название", "Год издания", "Цена", "Новое издание", "Аннотация" };
                    ShowMatrixInGrid(dataGridViewBooks_KAS, new string[0, 7], headers);
                }

                int nextId = dataGridViewBooks_KAS.Rows.Count + 1;
                dataGridViewBooks_KAS.Rows.Add(nextId.ToString(), "Автор", "Название книги", "2026", "500", "Да", "Краткая аннотация");
                booksMatrix = ReadMatrixFromGrid(dataGridViewBooks_KAS);
            }
        }

        private void toolStripMenuItemDelete_KAS_Click(object sender, EventArgs e)
        {
            DataGridView currentGrid;
            if (tabControlLibrary_KAS.SelectedIndex == 1)
            {
                currentGrid = dataGridViewReaders_KAS;
            }
            else
            {
                currentGrid = dataGridViewBooks_KAS;
            }
            if (currentGrid.SelectedRows.Count > 0)
            {
                DialogResult answer = MessageBox.Show("Вы точно хотите удалить выбранную строку?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer == DialogResult.Yes)
                {
                    currentGrid.Rows.RemoveAt(currentGrid.SelectedRows[0].Index);

                    // Обновляем массив в памяти после удаления
                    if (tabControlLibrary_KAS.SelectedIndex == 1)
                    {
                        readersMatrix = ReadMatrixFromGrid(dataGridViewReaders_KAS);
                    }
                    else
                    {
                        booksMatrix = ReadMatrixFromGrid(dataGridViewBooks_KAS);
                    }
                }
            }
            else
            {
                MessageBox.Show("Сначала выделите строку для удаления (кликните по левому краю строки или по любой ячейке).", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripButtonAdd_KAS_Click(object sender, EventArgs e)
        {
            toolStripMenuItemAdd_KAS.PerformClick();
        }

        private void toolStripButtonDelete_KAS_Click(object sender, EventArgs e)
        {
            toolStripMenuItemDelete_KAS.PerformClick();
        }

        private void textBoxSearchBook_KAS_TextChanged(object sender, EventArgs e)
        {
            UpdateBooksView();
        }
        private void checkBoxOnlyNew_KAS_CheckedChanged(object sender, EventArgs e)
        {
            UpdateBooksView();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBooksView();
        }

        private void buttonResetBooksFilter_KAS_Click(object sender, EventArgs e)
        {
            textBoxSearchBook_KAS.Text = "";
            checkBoxOnlyNew_KAS.Checked = false;
            comboBoxSortBooks_KAS.SelectedIndex = 0;

            string[] headers = { "ID", "Автор", "Название", "Год издания", "Цена", "Новое издание", "Аннотация" };
            ShowMatrixInGrid(dataGridViewBooks_KAS, booksMatrix, headers);

        }

        private void textBoxSearchReader_KAS_TextChanged(object sender, EventArgs e)
        {
            UpdateReadersView();
        }

        private void checkBoxActiveLoans_KAS_CheckedChanged(object sender, EventArgs e)
        {
            UpdateReadersView();
        }

        private void buttonUpdateStats_KAS_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks_KAS.Rows.Count > 0)
            {
                booksMatrix = ReadMatrixFromGrid(dataGridViewBooks_KAS);
            }

            UpdateStatisticsAndChart();
        }

        private void toolStripMenuItemManual_KAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Краткое руководство пользователя:\n\n" +
                "1. Загрузка: нажмите «Загрузить» (или Файл -> Открыть), чтобы выбрать CSV-файл с книгами или читателями.\n" +
                "2. Редактирование: кликните дважды по любой ячейке таблицы, чтобы изменить текст.\n" +
                "3. Добавление и удаление: используйте кнопки «Добавить» и «Удалить» на панели инструментов.\n" +
                "4. Поиск и сортировка: используйте строку поиска, галочки фильтров и список сортировки над таблицей.\n" +
                "5. Статистика и график: перейдите на 3-ю вкладку и нажмите «Обновить статистику».\n" +
                "6. Сохранение: нажмите «Сохранить», чтобы записать изменения в CSV-файл.",
                "Руководство пользователя",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void toolStripMenuItemAbout_KAS_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
        private void toolStripMenuItemExit_KAS_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripButtonManual_KAS_Click(object sender, EventArgs e)
        {
            toolStripMenuItemManual_KAS.PerformClick();
        }

        private void toolStripButtonAbout_KAS_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void toolTipLibrary_KAS_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}

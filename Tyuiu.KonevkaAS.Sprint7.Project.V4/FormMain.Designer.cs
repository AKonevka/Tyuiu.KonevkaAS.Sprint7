namespace Tyuiu.KonevkaAS.Sprint7.Project.V4
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            tabControlLibrary_KAS = new TabControl();
            tabPageBooks_KAS = new TabPage();
            dataGridViewBooks_KAS = new DataGridView();
            panel = new Panel();
            buttonResetBooksFilter_KAS = new Button();
            comboBoxSortBooks_KAS = new ComboBox();
            checkBoxOnlyNew_KAS = new CheckBox();
            textBoxSearchBook_KAS = new TextBox();
            labelSearchBook_KAS = new Label();
            tabPageReaders_KAS = new TabPage();
            dataGridViewReaders_KAS = new DataGridView();
            panelReadersControls_KAS = new Panel();
            checkBoxActiveLoans_KAS = new CheckBox();
            textBoxSearchReader_KAS = new TextBox();
            labelSearchReader_KAS = new Label();
            tabPageAnalytics_KAS = new TabPage();
            tableLayoutPanelStats_KAS = new TableLayoutPanel();
            groupBoxSummary_KAS = new GroupBox();
            buttonUpdateStats_KAS = new Button();
            labelValueNewCount_KAS = new Label();
            labelTitleNewCount_KAS = new Label();
            labelValueMinMaxPrice_KAS = new Label();
            labelTitleMinMaxPrice_KAS = new Label();
            labelValueAvgPrice_KAS = new Label();
            labelTitleAvgPrice_KAS = new Label();
            labelValueTotalCost_KAS = new Label();
            labelTitleTotalCost_KAS = new Label();
            labelValueTotalBooks_KAS = new Label();
            labelTitleTotalBooks_KAS = new Label();
            chartBooksStats_KAS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            paneltop_KAS = new Panel();
            toolStripQuickActions_KAS = new ToolStrip();
            toolStripButtonLoad_KAS = new ToolStripButton();
            toolStripButtonSave_KAS = new ToolStripButton();
            toolStripSeparatorOne_KAS = new ToolStripSeparator();
            toolStripButtonAdd_KAS = new ToolStripButton();
            toolStripButtonDelete_KAS = new ToolStripButton();
            toolStripSeparatorTwo_KAS = new ToolStripSeparator();
            toolStripButtonManual_KAS = new ToolStripButton();
            toolStripButtonAbout_KAS = new ToolStripButton();
            menuStripMain_KAS = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItemFile_KAS = new ToolStripMenuItem();
            toolStripMenuItemOpenBooks_KAS = new ToolStripMenuItem();
            toolStripMenuItemOpenReaders_KAS = new ToolStripMenuItem();
            toolStripMenuItemSave_KAS = new ToolStripMenuItem();
            toolStripMenuItemExit_KAS = new ToolStripMenuItem();
            toolStripMenuItemData_KAS = new ToolStripMenuItem();
            toolStripMenuItemAdd_KAS = new ToolStripMenuItem();
            toolStripMenuItemDelete_KAS = new ToolStripMenuItem();
            toolStripMenuItemHelp_KAS = new ToolStripMenuItem();
            toolStripMenuItemManual_KAS = new ToolStripMenuItem();
            toolStripMenuItemAbout_KAS = new ToolStripMenuItem();
            panelDonw_KAS = new Panel();
            openFileDialogLibrary_KAS = new OpenFileDialog();
            saveFileDialogLibrary_KAS = new SaveFileDialog();
            toolTipLibrary_KAS = new ToolTip(components);
            tabControlLibrary_KAS.SuspendLayout();
            tabPageBooks_KAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_KAS).BeginInit();
            panel.SuspendLayout();
            tabPageReaders_KAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReaders_KAS).BeginInit();
            panelReadersControls_KAS.SuspendLayout();
            tabPageAnalytics_KAS.SuspendLayout();
            tableLayoutPanelStats_KAS.SuspendLayout();
            groupBoxSummary_KAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartBooksStats_KAS).BeginInit();
            paneltop_KAS.SuspendLayout();
            toolStripQuickActions_KAS.SuspendLayout();
            menuStripMain_KAS.SuspendLayout();
            panelDonw_KAS.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlLibrary_KAS
            // 
            tabControlLibrary_KAS.Controls.Add(tabPageBooks_KAS);
            tabControlLibrary_KAS.Controls.Add(tabPageReaders_KAS);
            tabControlLibrary_KAS.Controls.Add(tabPageAnalytics_KAS);
            tabControlLibrary_KAS.Dock = DockStyle.Fill;
            tabControlLibrary_KAS.Location = new Point(0, 0);
            tabControlLibrary_KAS.Name = "tabControlLibrary_KAS";
            tabControlLibrary_KAS.SelectedIndex = 0;
            tabControlLibrary_KAS.Size = new Size(796, 355);
            tabControlLibrary_KAS.TabIndex = 0;
            // 
            // tabPageBooks_KAS
            // 
            tabPageBooks_KAS.Controls.Add(dataGridViewBooks_KAS);
            tabPageBooks_KAS.Controls.Add(panel);
            tabPageBooks_KAS.Location = new Point(4, 29);
            tabPageBooks_KAS.Name = "tabPageBooks_KAS";
            tabPageBooks_KAS.Padding = new Padding(3);
            tabPageBooks_KAS.Size = new Size(788, 322);
            tabPageBooks_KAS.TabIndex = 0;
            tabPageBooks_KAS.Text = "Каталог книг";
            tabPageBooks_KAS.UseVisualStyleBackColor = true;
            // 
            // dataGridViewBooks_KAS
            // 
            dataGridViewBooks_KAS.AllowUserToAddRows = false;
            dataGridViewBooks_KAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBooks_KAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks_KAS.Dock = DockStyle.Fill;
            dataGridViewBooks_KAS.Location = new Point(3, 70);
            dataGridViewBooks_KAS.Name = "dataGridViewBooks_KAS";
            dataGridViewBooks_KAS.RowHeadersWidth = 51;
            dataGridViewBooks_KAS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBooks_KAS.Size = new Size(782, 249);
            dataGridViewBooks_KAS.TabIndex = 1;
            toolTipLibrary_KAS.SetToolTip(dataGridViewBooks_KAS, "Дважды кликните по ячейке для редактирования данных книги");
            // 
            // panel
            // 
            panel.Controls.Add(buttonResetBooksFilter_KAS);
            panel.Controls.Add(comboBoxSortBooks_KAS);
            panel.Controls.Add(checkBoxOnlyNew_KAS);
            panel.Controls.Add(textBoxSearchBook_KAS);
            panel.Controls.Add(labelSearchBook_KAS);
            panel.Dock = DockStyle.Top;
            panel.Location = new Point(3, 3);
            panel.Name = "panel";
            panel.Size = new Size(782, 67);
            panel.TabIndex = 0;
            // 
            // buttonResetBooksFilter_KAS
            // 
            buttonResetBooksFilter_KAS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonResetBooksFilter_KAS.Cursor = Cursors.Hand;
            buttonResetBooksFilter_KAS.Location = new Point(683, 29);
            buttonResetBooksFilter_KAS.Name = "buttonResetBooksFilter_KAS";
            buttonResetBooksFilter_KAS.Size = new Size(94, 29);
            buttonResetBooksFilter_KAS.TabIndex = 4;
            buttonResetBooksFilter_KAS.Text = "Сброс";
            toolTipLibrary_KAS.SetToolTip(buttonResetBooksFilter_KAS, "Очистить строку поиска, снять фильтры и вернуть исходный порядок книг");
            buttonResetBooksFilter_KAS.UseVisualStyleBackColor = true;
            buttonResetBooksFilter_KAS.Click += buttonResetBooksFilter_KAS_Click;
            // 
            // comboBoxSortBooks_KAS
            // 
            comboBoxSortBooks_KAS.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortBooks_KAS.FormattingEnabled = true;
            comboBoxSortBooks_KAS.Items.AddRange(new object[] { "Без сортировки", "По году (возр.)", "По году (убыв.)", "По цене" });
            comboBoxSortBooks_KAS.Location = new Point(338, 32);
            comboBoxSortBooks_KAS.Name = "comboBoxSortBooks_KAS";
            comboBoxSortBooks_KAS.Size = new Size(151, 28);
            comboBoxSortBooks_KAS.TabIndex = 3;
            toolTipLibrary_KAS.SetToolTip(comboBoxSortBooks_KAS, "Выберите порядок сортировки книг по году издания или цене");
            comboBoxSortBooks_KAS.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // checkBoxOnlyNew_KAS
            // 
            checkBoxOnlyNew_KAS.AutoSize = true;
            checkBoxOnlyNew_KAS.Location = new Point(141, 34);
            checkBoxOnlyNew_KAS.Name = "checkBoxOnlyNew_KAS";
            checkBoxOnlyNew_KAS.Size = new Size(191, 24);
            checkBoxOnlyNew_KAS.TabIndex = 2;
            checkBoxOnlyNew_KAS.Text = "Только новые издания";
            toolTipLibrary_KAS.SetToolTip(checkBoxOnlyNew_KAS, "Показать в таблице только книги со статусом нового издания");
            checkBoxOnlyNew_KAS.UseVisualStyleBackColor = true;
            checkBoxOnlyNew_KAS.CheckedChanged += checkBoxOnlyNew_KAS_CheckedChanged;
            // 
            // textBoxSearchBook_KAS
            // 
            textBoxSearchBook_KAS.Location = new Point(3, 34);
            textBoxSearchBook_KAS.Name = "textBoxSearchBook_KAS";
            textBoxSearchBook_KAS.Size = new Size(125, 27);
            textBoxSearchBook_KAS.TabIndex = 1;
            toolTipLibrary_KAS.SetToolTip(textBoxSearchBook_KAS, "Введите фамилию автора, название книги или слово из аннотации");
            textBoxSearchBook_KAS.TextChanged += textBoxSearchBook_KAS_TextChanged;
            // 
            // labelSearchBook_KAS
            // 
            labelSearchBook_KAS.AutoSize = true;
            labelSearchBook_KAS.Location = new Point(38, 11);
            labelSearchBook_KAS.Name = "labelSearchBook_KAS";
            labelSearchBook_KAS.Size = new Size(55, 20);
            labelSearchBook_KAS.TabIndex = 0;
            labelSearchBook_KAS.Text = "Поиск:";
            // 
            // tabPageReaders_KAS
            // 
            tabPageReaders_KAS.Controls.Add(dataGridViewReaders_KAS);
            tabPageReaders_KAS.Controls.Add(panelReadersControls_KAS);
            tabPageReaders_KAS.Location = new Point(4, 29);
            tabPageReaders_KAS.Name = "tabPageReaders_KAS";
            tabPageReaders_KAS.Padding = new Padding(3);
            tabPageReaders_KAS.Size = new Size(788, 322);
            tabPageReaders_KAS.TabIndex = 1;
            tabPageReaders_KAS.Text = "Читатели и выдача";
            tabPageReaders_KAS.UseVisualStyleBackColor = true;
            // 
            // dataGridViewReaders_KAS
            // 
            dataGridViewReaders_KAS.AllowUserToAddRows = false;
            dataGridViewReaders_KAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReaders_KAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReaders_KAS.Dock = DockStyle.Fill;
            dataGridViewReaders_KAS.Location = new Point(3, 75);
            dataGridViewReaders_KAS.Name = "dataGridViewReaders_KAS";
            dataGridViewReaders_KAS.RowHeadersWidth = 51;
            dataGridViewReaders_KAS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReaders_KAS.Size = new Size(782, 244);
            dataGridViewReaders_KAS.TabIndex = 1;
            // 
            // panelReadersControls_KAS
            // 
            panelReadersControls_KAS.Controls.Add(checkBoxActiveLoans_KAS);
            panelReadersControls_KAS.Controls.Add(textBoxSearchReader_KAS);
            panelReadersControls_KAS.Controls.Add(labelSearchReader_KAS);
            panelReadersControls_KAS.Dock = DockStyle.Top;
            panelReadersControls_KAS.Location = new Point(3, 3);
            panelReadersControls_KAS.Name = "panelReadersControls_KAS";
            panelReadersControls_KAS.Size = new Size(782, 72);
            panelReadersControls_KAS.TabIndex = 0;
            // 
            // checkBoxActiveLoans_KAS
            // 
            checkBoxActiveLoans_KAS.AutoSize = true;
            checkBoxActiveLoans_KAS.Location = new Point(175, 39);
            checkBoxActiveLoans_KAS.Name = "checkBoxActiveLoans_KAS";
            checkBoxActiveLoans_KAS.Size = new Size(136, 24);
            checkBoxActiveLoans_KAS.TabIndex = 2;
            checkBoxActiveLoans_KAS.Text = "Книги на руках";
            toolTipLibrary_KAS.SetToolTip(checkBoxActiveLoans_KAS, "Показать только читателей, которые ещё не сдали книгу в библиотеку");
            checkBoxActiveLoans_KAS.UseVisualStyleBackColor = true;
            checkBoxActiveLoans_KAS.CheckedChanged += checkBoxActiveLoans_KAS_CheckedChanged;
            // 
            // textBoxSearchReader_KAS
            // 
            textBoxSearchReader_KAS.Location = new Point(15, 37);
            textBoxSearchReader_KAS.Name = "textBoxSearchReader_KAS";
            textBoxSearchReader_KAS.Size = new Size(154, 27);
            textBoxSearchReader_KAS.TabIndex = 1;
            toolTipLibrary_KAS.SetToolTip(textBoxSearchReader_KAS, "Введите ФИО читателя или номер читательского билета для поиска");
            textBoxSearchReader_KAS.TextChanged += textBoxSearchReader_KAS_TextChanged;
            // 
            // labelSearchReader_KAS
            // 
            labelSearchReader_KAS.AutoSize = true;
            labelSearchReader_KAS.Location = new Point(32, 14);
            labelSearchReader_KAS.Name = "labelSearchReader_KAS";
            labelSearchReader_KAS.Size = new Size(120, 20);
            labelSearchReader_KAS.TabIndex = 0;
            labelSearchReader_KAS.Text = "Поиск читателя:";
            labelSearchReader_KAS.Click += label1_Click;
            // 
            // tabPageAnalytics_KAS
            // 
            tabPageAnalytics_KAS.Controls.Add(tableLayoutPanelStats_KAS);
            tabPageAnalytics_KAS.Location = new Point(4, 29);
            tabPageAnalytics_KAS.Name = "tabPageAnalytics_KAS";
            tabPageAnalytics_KAS.Size = new Size(788, 322);
            tabPageAnalytics_KAS.TabIndex = 2;
            tabPageAnalytics_KAS.Text = "Статистика и график";
            tabPageAnalytics_KAS.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanelStats_KAS
            // 
            tableLayoutPanelStats_KAS.ColumnCount = 2;
            tableLayoutPanelStats_KAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanelStats_KAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tableLayoutPanelStats_KAS.Controls.Add(groupBoxSummary_KAS, 0, 0);
            tableLayoutPanelStats_KAS.Controls.Add(chartBooksStats_KAS, 1, 0);
            tableLayoutPanelStats_KAS.Dock = DockStyle.Fill;
            tableLayoutPanelStats_KAS.Location = new Point(0, 0);
            tableLayoutPanelStats_KAS.Name = "tableLayoutPanelStats_KAS";
            tableLayoutPanelStats_KAS.RowCount = 1;
            tableLayoutPanelStats_KAS.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelStats_KAS.Size = new Size(788, 322);
            tableLayoutPanelStats_KAS.TabIndex = 0;
            // 
            // groupBoxSummary_KAS
            // 
            groupBoxSummary_KAS.Controls.Add(buttonUpdateStats_KAS);
            groupBoxSummary_KAS.Controls.Add(labelValueNewCount_KAS);
            groupBoxSummary_KAS.Controls.Add(labelTitleNewCount_KAS);
            groupBoxSummary_KAS.Controls.Add(labelValueMinMaxPrice_KAS);
            groupBoxSummary_KAS.Controls.Add(labelTitleMinMaxPrice_KAS);
            groupBoxSummary_KAS.Controls.Add(labelValueAvgPrice_KAS);
            groupBoxSummary_KAS.Controls.Add(labelTitleAvgPrice_KAS);
            groupBoxSummary_KAS.Controls.Add(labelValueTotalCost_KAS);
            groupBoxSummary_KAS.Controls.Add(labelTitleTotalCost_KAS);
            groupBoxSummary_KAS.Controls.Add(labelValueTotalBooks_KAS);
            groupBoxSummary_KAS.Controls.Add(labelTitleTotalBooks_KAS);
            groupBoxSummary_KAS.Dock = DockStyle.Fill;
            groupBoxSummary_KAS.Location = new Point(3, 3);
            groupBoxSummary_KAS.Name = "groupBoxSummary_KAS";
            groupBoxSummary_KAS.Size = new Size(269, 316);
            groupBoxSummary_KAS.TabIndex = 0;
            groupBoxSummary_KAS.TabStop = false;
            groupBoxSummary_KAS.Text = "Сводная статистика фонда";
            groupBoxSummary_KAS.Enter += groupBoxSummary_KAS_Enter;
            // 
            // buttonUpdateStats_KAS
            // 
            buttonUpdateStats_KAS.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonUpdateStats_KAS.Location = new Point(20, 236);
            buttonUpdateStats_KAS.Name = "buttonUpdateStats_KAS";
            buttonUpdateStats_KAS.Size = new Size(227, 44);
            buttonUpdateStats_KAS.TabIndex = 10;
            buttonUpdateStats_KAS.Text = "Обновить статистику";
            toolTipLibrary_KAS.SetToolTip(buttonUpdateStats_KAS, "Пересчитать показатели библиотечного фонда и обновить гистограмму цен");
            buttonUpdateStats_KAS.UseVisualStyleBackColor = true;
            buttonUpdateStats_KAS.Click += buttonUpdateStats_KAS_Click;
            // 
            // labelValueNewCount_KAS
            // 
            labelValueNewCount_KAS.Anchor = AnchorStyles.Right;
            labelValueNewCount_KAS.AutoSize = true;
            labelValueNewCount_KAS.Location = new Point(263, 170);
            labelValueNewCount_KAS.Name = "labelValueNewCount_KAS";
            labelValueNewCount_KAS.Size = new Size(0, 20);
            labelValueNewCount_KAS.TabIndex = 9;
            // 
            // labelTitleNewCount_KAS
            // 
            labelTitleNewCount_KAS.Anchor = AnchorStyles.Left;
            labelTitleNewCount_KAS.AutoSize = true;
            labelTitleNewCount_KAS.Location = new Point(6, 170);
            labelTitleNewCount_KAS.Name = "labelTitleNewCount_KAS";
            labelTitleNewCount_KAS.Size = new Size(204, 20);
            labelTitleNewCount_KAS.TabIndex = 8;
            labelTitleNewCount_KAS.Text = "Количество новых изданий:";
            // 
            // labelValueMinMaxPrice_KAS
            // 
            labelValueMinMaxPrice_KAS.Anchor = AnchorStyles.Right;
            labelValueMinMaxPrice_KAS.AutoSize = true;
            labelValueMinMaxPrice_KAS.Location = new Point(263, 136);
            labelValueMinMaxPrice_KAS.Name = "labelValueMinMaxPrice_KAS";
            labelValueMinMaxPrice_KAS.Size = new Size(0, 20);
            labelValueMinMaxPrice_KAS.TabIndex = 7;
            // 
            // labelTitleMinMaxPrice_KAS
            // 
            labelTitleMinMaxPrice_KAS.Anchor = AnchorStyles.Left;
            labelTitleMinMaxPrice_KAS.AutoSize = true;
            labelTitleMinMaxPrice_KAS.Location = new Point(6, 136);
            labelTitleMinMaxPrice_KAS.Name = "labelTitleMinMaxPrice_KAS";
            labelTitleMinMaxPrice_KAS.Size = new Size(130, 20);
            labelTitleMinMaxPrice_KAS.TabIndex = 6;
            labelTitleMinMaxPrice_KAS.Text = "Мин / Макс цена:";
            // 
            // labelValueAvgPrice_KAS
            // 
            labelValueAvgPrice_KAS.Anchor = AnchorStyles.Right;
            labelValueAvgPrice_KAS.AutoSize = true;
            labelValueAvgPrice_KAS.Location = new Point(263, 104);
            labelValueAvgPrice_KAS.Name = "labelValueAvgPrice_KAS";
            labelValueAvgPrice_KAS.Size = new Size(0, 20);
            labelValueAvgPrice_KAS.TabIndex = 5;
            // 
            // labelTitleAvgPrice_KAS
            // 
            labelTitleAvgPrice_KAS.Anchor = AnchorStyles.Left;
            labelTitleAvgPrice_KAS.AutoSize = true;
            labelTitleAvgPrice_KAS.Location = new Point(6, 104);
            labelTitleAvgPrice_KAS.Name = "labelTitleAvgPrice_KAS";
            labelTitleAvgPrice_KAS.Size = new Size(153, 20);
            labelTitleAvgPrice_KAS.TabIndex = 4;
            labelTitleAvgPrice_KAS.Text = "Средняя цена книги:";
            // 
            // labelValueTotalCost_KAS
            // 
            labelValueTotalCost_KAS.Anchor = AnchorStyles.Right;
            labelValueTotalCost_KAS.AutoSize = true;
            labelValueTotalCost_KAS.Location = new Point(263, 69);
            labelValueTotalCost_KAS.Name = "labelValueTotalCost_KAS";
            labelValueTotalCost_KAS.Size = new Size(0, 20);
            labelValueTotalCost_KAS.TabIndex = 3;
            // 
            // labelTitleTotalCost_KAS
            // 
            labelTitleTotalCost_KAS.Anchor = AnchorStyles.Left;
            labelTitleTotalCost_KAS.AutoSize = true;
            labelTitleTotalCost_KAS.Location = new Point(6, 69);
            labelTitleTotalCost_KAS.Name = "labelTitleTotalCost_KAS";
            labelTitleTotalCost_KAS.Size = new Size(184, 20);
            labelTitleTotalCost_KAS.TabIndex = 2;
            labelTitleTotalCost_KAS.Text = "Общая стоимость фонда:";
            labelTitleTotalCost_KAS.Click += labelTitleTotalCost_KAS_Click;
            // 
            // labelValueTotalBooks_KAS
            // 
            labelValueTotalBooks_KAS.Anchor = AnchorStyles.Right;
            labelValueTotalBooks_KAS.AutoSize = true;
            labelValueTotalBooks_KAS.Location = new Point(238, 36);
            labelValueTotalBooks_KAS.Name = "labelValueTotalBooks_KAS";
            labelValueTotalBooks_KAS.Size = new Size(0, 20);
            labelValueTotalBooks_KAS.TabIndex = 1;
            // 
            // labelTitleTotalBooks_KAS
            // 
            labelTitleTotalBooks_KAS.Anchor = AnchorStyles.Left;
            labelTitleTotalBooks_KAS.AutoSize = true;
            labelTitleTotalBooks_KAS.Location = new Point(6, 36);
            labelTitleTotalBooks_KAS.Name = "labelTitleTotalBooks_KAS";
            labelTitleTotalBooks_KAS.Size = new Size(146, 20);
            labelTitleTotalBooks_KAS.TabIndex = 0;
            labelTitleTotalBooks_KAS.Text = "Всего книг в фонде:";
            // 
            // chartBooksStats_KAS
            // 
            chartArea1.Name = "ChartArea1";
            chartBooksStats_KAS.ChartAreas.Add(chartArea1);
            chartBooksStats_KAS.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartBooksStats_KAS.Legends.Add(legend1);
            chartBooksStats_KAS.Location = new Point(278, 3);
            chartBooksStats_KAS.Name = "chartBooksStats_KAS";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartBooksStats_KAS.Series.Add(series1);
            chartBooksStats_KAS.Size = new Size(507, 316);
            chartBooksStats_KAS.TabIndex = 1;
            chartBooksStats_KAS.Text = "chart1";
            toolTipLibrary_KAS.SetToolTip(chartBooksStats_KAS, "Диаграмма распределения стоимости книг в библиотечном фонде");
            // 
            // paneltop_KAS
            // 
            paneltop_KAS.Controls.Add(toolStripQuickActions_KAS);
            paneltop_KAS.Controls.Add(menuStripMain_KAS);
            paneltop_KAS.Dock = DockStyle.Top;
            paneltop_KAS.Location = new Point(0, 0);
            paneltop_KAS.Name = "paneltop_KAS";
            paneltop_KAS.Size = new Size(796, 78);
            paneltop_KAS.TabIndex = 1;
            paneltop_KAS.Paint += paneltop_KAS_Paint;
            // 
            // toolStripQuickActions_KAS
            // 
            toolStripQuickActions_KAS.Dock = DockStyle.Fill;
            toolStripQuickActions_KAS.ImageScalingSize = new Size(20, 20);
            toolStripQuickActions_KAS.Items.AddRange(new ToolStripItem[] { toolStripButtonLoad_KAS, toolStripButtonSave_KAS, toolStripSeparatorOne_KAS, toolStripButtonAdd_KAS, toolStripButtonDelete_KAS, toolStripSeparatorTwo_KAS, toolStripButtonManual_KAS, toolStripButtonAbout_KAS });
            toolStripQuickActions_KAS.Location = new Point(0, 28);
            toolStripQuickActions_KAS.Name = "toolStripQuickActions_KAS";
            toolStripQuickActions_KAS.Size = new Size(796, 50);
            toolStripQuickActions_KAS.TabIndex = 1;
            toolStripQuickActions_KAS.Text = "toolStrip1";
            // 
            // toolStripButtonLoad_KAS
            // 
            toolStripButtonLoad_KAS.BackColor = Color.White;
            toolStripButtonLoad_KAS.Image = (Image)resources.GetObject("toolStripButtonLoad_KAS.Image");
            toolStripButtonLoad_KAS.ImageTransparentColor = Color.Magenta;
            toolStripButtonLoad_KAS.Name = "toolStripButtonLoad_KAS";
            toolStripButtonLoad_KAS.Size = new Size(101, 47);
            toolStripButtonLoad_KAS.Text = "Загрузить";
            toolStripButtonLoad_KAS.ToolTipText = "Загрузить данные из CSV-файла для текущей вкладки";
            toolStripButtonLoad_KAS.Click += toolStripButtonLoad_KAS_Click;
            // 
            // toolStripButtonSave_KAS
            // 
            toolStripButtonSave_KAS.Image = (Image)resources.GetObject("toolStripButtonSave_KAS.Image");
            toolStripButtonSave_KAS.ImageTransparentColor = Color.Magenta;
            toolStripButtonSave_KAS.Name = "toolStripButtonSave_KAS";
            toolStripButtonSave_KAS.Size = new Size(107, 47);
            toolStripButtonSave_KAS.Text = "Сохранить";
            toolStripButtonSave_KAS.ToolTipText = "Сохранить текущую таблицу в CSV-файл";
            toolStripButtonSave_KAS.Click += toolStripButtonSave_KAS_Click;
            // 
            // toolStripSeparatorOne_KAS
            // 
            toolStripSeparatorOne_KAS.Name = "toolStripSeparatorOne_KAS";
            toolStripSeparatorOne_KAS.Size = new Size(6, 50);
            // 
            // toolStripButtonAdd_KAS
            // 
            toolStripButtonAdd_KAS.Image = (Image)resources.GetObject("toolStripButtonAdd_KAS.Image");
            toolStripButtonAdd_KAS.ImageTransparentColor = Color.Magenta;
            toolStripButtonAdd_KAS.Name = "toolStripButtonAdd_KAS";
            toolStripButtonAdd_KAS.Size = new Size(152, 47);
            toolStripButtonAdd_KAS.Text = "Добавить запись";
            toolStripButtonAdd_KAS.ToolTipText = "Добавить новую пустую строку в таблицу";
            toolStripButtonAdd_KAS.Click += toolStripButtonAdd_KAS_Click;
            // 
            // toolStripButtonDelete_KAS
            // 
            toolStripButtonDelete_KAS.Image = (Image)resources.GetObject("toolStripButtonDelete_KAS.Image");
            toolStripButtonDelete_KAS.ImageTransparentColor = Color.Magenta;
            toolStripButtonDelete_KAS.Name = "toolStripButtonDelete_KAS";
            toolStripButtonDelete_KAS.Size = new Size(138, 47);
            toolStripButtonDelete_KAS.Text = "Удалить строку";
            toolStripButtonDelete_KAS.ToolTipText = "Удалить выделенную строку из таблицы";
            toolStripButtonDelete_KAS.Click += toolStripButtonDelete_KAS_Click;
            // 
            // toolStripSeparatorTwo_KAS
            // 
            toolStripSeparatorTwo_KAS.Name = "toolStripSeparatorTwo_KAS";
            toolStripSeparatorTwo_KAS.Size = new Size(6, 50);
            // 
            // toolStripButtonManual_KAS
            // 
            toolStripButtonManual_KAS.Image = (Image)resources.GetObject("toolStripButtonManual_KAS.Image");
            toolStripButtonManual_KAS.ImageTransparentColor = Color.Magenta;
            toolStripButtonManual_KAS.Name = "toolStripButtonManual_KAS";
            toolStripButtonManual_KAS.Size = new Size(119, 47);
            toolStripButtonManual_KAS.Text = "Руководство";
            toolStripButtonManual_KAS.ToolTipText = "Открыть краткое руководство пользователя";
            toolStripButtonManual_KAS.Click += toolStripButtonManual_KAS_Click;
            // 
            // toolStripButtonAbout_KAS
            // 
            toolStripButtonAbout_KAS.Image = (Image)resources.GetObject("toolStripButtonAbout_KAS.Image");
            toolStripButtonAbout_KAS.ImageTransparentColor = Color.Magenta;
            toolStripButtonAbout_KAS.Name = "toolStripButtonAbout_KAS";
            toolStripButtonAbout_KAS.Size = new Size(128, 47);
            toolStripButtonAbout_KAS.Text = "О программе";
            toolStripButtonAbout_KAS.ToolTipText = "Показать информацию о программе и разработчике";
            toolStripButtonAbout_KAS.Click += toolStripButtonAbout_KAS_Click;
            // 
            // menuStripMain_KAS
            // 
            menuStripMain_KAS.ImageScalingSize = new Size(20, 20);
            menuStripMain_KAS.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItemFile_KAS, toolStripMenuItemData_KAS, toolStripMenuItemHelp_KAS });
            menuStripMain_KAS.Location = new Point(0, 0);
            menuStripMain_KAS.Name = "menuStripMain_KAS";
            menuStripMain_KAS.Size = new Size(796, 28);
            menuStripMain_KAS.TabIndex = 0;
            menuStripMain_KAS.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(14, 24);
            // 
            // toolStripMenuItemFile_KAS
            // 
            toolStripMenuItemFile_KAS.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemOpenBooks_KAS, toolStripMenuItemOpenReaders_KAS, toolStripMenuItemSave_KAS, toolStripMenuItemExit_KAS });
            toolStripMenuItemFile_KAS.Name = "toolStripMenuItemFile_KAS";
            toolStripMenuItemFile_KAS.Size = new Size(59, 24);
            toolStripMenuItemFile_KAS.Text = "Файл";
            // 
            // toolStripMenuItemOpenBooks_KAS
            // 
            toolStripMenuItemOpenBooks_KAS.Name = "toolStripMenuItemOpenBooks_KAS";
            toolStripMenuItemOpenBooks_KAS.Size = new Size(276, 26);
            toolStripMenuItemOpenBooks_KAS.Text = "Открыть каталог книг";
            toolStripMenuItemOpenBooks_KAS.Click += toolStripMenuItemOpenBooks_KAS_Click;
            // 
            // toolStripMenuItemOpenReaders_KAS
            // 
            toolStripMenuItemOpenReaders_KAS.Name = "toolStripMenuItemOpenReaders_KAS";
            toolStripMenuItemOpenReaders_KAS.Size = new Size(276, 26);
            toolStripMenuItemOpenReaders_KAS.Text = "Открыть список читателей";
            toolStripMenuItemOpenReaders_KAS.Click += toolStripMenuItemOpenReaders_KAS_Click;
            // 
            // toolStripMenuItemSave_KAS
            // 
            toolStripMenuItemSave_KAS.Name = "toolStripMenuItemSave_KAS";
            toolStripMenuItemSave_KAS.Size = new Size(276, 26);
            toolStripMenuItemSave_KAS.Text = "Сохранить изменения";
            toolStripMenuItemSave_KAS.Click += toolStripMenuItemSave_KAS_Click;
            // 
            // toolStripMenuItemExit_KAS
            // 
            toolStripMenuItemExit_KAS.Name = "toolStripMenuItemExit_KAS";
            toolStripMenuItemExit_KAS.Size = new Size(276, 26);
            toolStripMenuItemExit_KAS.Text = "Выход";
            toolStripMenuItemExit_KAS.Click += toolStripMenuItemExit_KAS_Click;
            // 
            // toolStripMenuItemData_KAS
            // 
            toolStripMenuItemData_KAS.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemAdd_KAS, toolStripMenuItemDelete_KAS });
            toolStripMenuItemData_KAS.Name = "toolStripMenuItemData_KAS";
            toolStripMenuItemData_KAS.Size = new Size(78, 24);
            toolStripMenuItemData_KAS.Text = "Данные";
            // 
            // toolStripMenuItemAdd_KAS
            // 
            toolStripMenuItemAdd_KAS.Name = "toolStripMenuItemAdd_KAS";
            toolStripMenuItemAdd_KAS.Size = new Size(232, 26);
            toolStripMenuItemAdd_KAS.Text = "Добавить запись";
            toolStripMenuItemAdd_KAS.Click += toolStripMenuItemAdd_KAS_Click;
            // 
            // toolStripMenuItemDelete_KAS
            // 
            toolStripMenuItemDelete_KAS.Name = "toolStripMenuItemDelete_KAS";
            toolStripMenuItemDelete_KAS.Size = new Size(232, 26);
            toolStripMenuItemDelete_KAS.Text = "Удалить выбранное";
            toolStripMenuItemDelete_KAS.Click += toolStripMenuItemDelete_KAS_Click;
            // 
            // toolStripMenuItemHelp_KAS
            // 
            toolStripMenuItemHelp_KAS.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemManual_KAS, toolStripMenuItemAbout_KAS });
            toolStripMenuItemHelp_KAS.Name = "toolStripMenuItemHelp_KAS";
            toolStripMenuItemHelp_KAS.Size = new Size(81, 24);
            toolStripMenuItemHelp_KAS.Text = "Справка";
            // 
            // toolStripMenuItemManual_KAS
            // 
            toolStripMenuItemManual_KAS.Name = "toolStripMenuItemManual_KAS";
            toolStripMenuItemManual_KAS.Size = new Size(278, 26);
            toolStripMenuItemManual_KAS.Text = "Руководство пользователя";
            toolStripMenuItemManual_KAS.Click += toolStripMenuItemManual_KAS_Click;
            // 
            // toolStripMenuItemAbout_KAS
            // 
            toolStripMenuItemAbout_KAS.Name = "toolStripMenuItemAbout_KAS";
            toolStripMenuItemAbout_KAS.Size = new Size(278, 26);
            toolStripMenuItemAbout_KAS.Text = "О программе";
            toolStripMenuItemAbout_KAS.Click += toolStripMenuItemAbout_KAS_Click;
            // 
            // panelDonw_KAS
            // 
            panelDonw_KAS.AutoScroll = true;
            panelDonw_KAS.Controls.Add(tabControlLibrary_KAS);
            panelDonw_KAS.Dock = DockStyle.Fill;
            panelDonw_KAS.Location = new Point(0, 78);
            panelDonw_KAS.Name = "panelDonw_KAS";
            panelDonw_KAS.Size = new Size(796, 355);
            panelDonw_KAS.TabIndex = 2;
            // 
            // openFileDialogLibrary_KAS
            // 
            openFileDialogLibrary_KAS.FileName = "openFileDialog1";
            openFileDialogLibrary_KAS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // saveFileDialogLibrary_KAS
            // 
            saveFileDialogLibrary_KAS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // toolTipLibrary_KAS
            // 
            toolTipLibrary_KAS.IsBalloon = true;
            toolTipLibrary_KAS.ToolTipIcon = ToolTipIcon.Info;
            toolTipLibrary_KAS.ToolTipTitle = "Подсказка";
            toolTipLibrary_KAS.Popup += toolTipLibrary_KAS_Popup;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(796, 433);
            Controls.Add(panelDonw_KAS);
            Controls.Add(paneltop_KAS);
            MainMenuStrip = menuStripMain_KAS;
            Name = "FormMain";
            Text = "Спринт 7 | Проект V4 | Коневка А С";
            Load += Form1_Load;
            tabControlLibrary_KAS.ResumeLayout(false);
            tabPageBooks_KAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_KAS).EndInit();
            panel.ResumeLayout(false);
            panel.PerformLayout();
            tabPageReaders_KAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewReaders_KAS).EndInit();
            panelReadersControls_KAS.ResumeLayout(false);
            panelReadersControls_KAS.PerformLayout();
            tabPageAnalytics_KAS.ResumeLayout(false);
            tableLayoutPanelStats_KAS.ResumeLayout(false);
            groupBoxSummary_KAS.ResumeLayout(false);
            groupBoxSummary_KAS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartBooksStats_KAS).EndInit();
            paneltop_KAS.ResumeLayout(false);
            paneltop_KAS.PerformLayout();
            toolStripQuickActions_KAS.ResumeLayout(false);
            toolStripQuickActions_KAS.PerformLayout();
            menuStripMain_KAS.ResumeLayout(false);
            menuStripMain_KAS.PerformLayout();
            panelDonw_KAS.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabControlLibrary_KAS;
        private TabPage tabPageBooks_KAS;
        private TabPage tabPageReaders_KAS;
        private TabPage tabPageAnalytics_KAS;
        private Panel paneltop_KAS;
        private MenuStrip menuStripMain_KAS;
        private Panel panelDonw_KAS;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItemFile_KAS;
        private ToolStripMenuItem toolStripMenuItemOpenBooks_KAS;
        private ToolStripMenuItem toolStripMenuItemOpenReaders_KAS;
        private ToolStripMenuItem toolStripMenuItemSave_KAS;
        private ToolStripMenuItem toolStripMenuItemExit_KAS;
        private ToolStripMenuItem toolStripMenuItemData_KAS;
        private ToolStripMenuItem toolStripMenuItemAdd_KAS;
        private ToolStripMenuItem toolStripMenuItemDelete_KAS;
        private ToolStripMenuItem toolStripMenuItemHelp_KAS;
        private ToolStripMenuItem toolStripMenuItemManual_KAS;
        private ToolStripMenuItem toolStripMenuItemAbout_KAS;
        private ToolStrip toolStripQuickActions_KAS;
        private ToolStripButton toolStripButtonLoad_KAS;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButton2;
        private ToolStripSeparator toolStripSeparatorOne_KAS;
        private ToolStripButton toolStripButtonAdd_KAS;
        private ToolStripButton toolStripButtonDelete_KAS;
        private ToolStripSeparator toolStripSeparatorTwo_KAS;
        private ToolStripButton toolStripButtonManual_KAS;
        private ToolStripButton toolStripButtonAbout_KAS;
        private Panel panel;
        private ComboBox comboBoxSortBooks_KAS;
        private CheckBox checkBoxOnlyNew_KAS;
        private TextBox textBoxSearchBook_KAS;
        private Label labelSearchBook_KAS;

        private ToolStripButton toolStripButtonSave_KAS;
        private DataGridView dataGridViewBooks_KAS;
        private Button buttonResetBooksFilter_KAS;
        private Panel panelReadersControls_KAS;
        private Label labelSearchReader_KAS;
        private DataGridView dataGridViewReaders_KAS;
        private CheckBox checkBoxActiveLoans_KAS;
        private TextBox textBoxSearchReader_KAS;
        private TableLayoutPanel tableLayoutPanelStats_KAS;
        private GroupBox groupBoxSummary_KAS;
        private Label labelValueAvgPrice_KAS;
        private Label labelTitleAvgPrice_KAS;
        private Label labelValueTotalCost_KAS;
        private Label labelTitleTotalCost_KAS;
        private Label labelValueTotalBooks_KAS;
        private Label labelTitleTotalBooks_KAS;
        private Label labelTitleNewCount_KAS;
        private Label labelValueMinMaxPrice_KAS;
        private Label labelTitleMinMaxPrice_KAS;
        private Button buttonUpdateStats_KAS;
        private Label labelValueNewCount_KAS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBooksStats_KAS;
        private OpenFileDialog openFileDialogLibrary_KAS;
        private SaveFileDialog saveFileDialogLibrary_KAS;
        private ToolTip toolTipLibrary_KAS;
    }
}

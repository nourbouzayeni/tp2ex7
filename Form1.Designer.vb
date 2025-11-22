<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.annul = New System.Windows.Forms.Button()
        Me.btnajout = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtcode = New System.Windows.Forms.TextBox()
        Me.txtdesi = New System.Windows.Forms.TextBox()
        Me.txtprix = New System.Windows.Forms.TextBox()
        Me.txtqte = New System.Windows.Forms.TextBox()
        Me.btnstock = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.quantité = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.prix = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.designation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.code = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgv = New System.Windows.Forms.DataGridView()
        Me.btnaffiche = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'annul
        '
        Me.annul.BackColor = System.Drawing.Color.Red
        Me.annul.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.annul.ForeColor = System.Drawing.Color.Black
        Me.annul.Location = New System.Drawing.Point(224, 355)
        Me.annul.Name = "annul"
        Me.annul.Size = New System.Drawing.Size(106, 34)
        Me.annul.TabIndex = 0
        Me.annul.Text = "annuler"
        Me.annul.UseVisualStyleBackColor = False
        '
        'btnajout
        '
        Me.btnajout.BackColor = System.Drawing.Color.Green
        Me.btnajout.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnajout.ForeColor = System.Drawing.Color.Black
        Me.btnajout.Location = New System.Drawing.Point(105, 355)
        Me.btnajout.Name = "btnajout"
        Me.btnajout.Size = New System.Drawing.Size(99, 34)
        Me.btnajout.TabIndex = 1
        Me.btnajout.Text = "ajouter"
        Me.btnajout.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Coral
        Me.Label1.Location = New System.Drawing.Point(298, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(114, 32)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "tp2 ex7"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(102, 299)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 22)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "quantité"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(111, 268)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(39, 22)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "prix"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(102, 225)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(102, 22)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "désignation"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(102, 184)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 22)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "code"
        '
        'txtcode
        '
        Me.txtcode.Location = New System.Drawing.Point(208, 178)
        Me.txtcode.Name = "txtcode"
        Me.txtcode.Size = New System.Drawing.Size(100, 22)
        Me.txtcode.TabIndex = 9
        '
        'txtdesi
        '
        Me.txtdesi.Location = New System.Drawing.Point(208, 225)
        Me.txtdesi.Name = "txtdesi"
        Me.txtdesi.Size = New System.Drawing.Size(100, 22)
        Me.txtdesi.TabIndex = 10
        '
        'txtprix
        '
        Me.txtprix.Location = New System.Drawing.Point(208, 268)
        Me.txtprix.Name = "txtprix"
        Me.txtprix.Size = New System.Drawing.Size(100, 22)
        Me.txtprix.TabIndex = 11
        '
        'txtqte
        '
        Me.txtqte.Location = New System.Drawing.Point(208, 296)
        Me.txtqte.Name = "txtqte"
        Me.txtqte.Size = New System.Drawing.Size(100, 22)
        Me.txtqte.TabIndex = 12
        '
        'btnstock
        '
        Me.btnstock.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstock.ForeColor = System.Drawing.Color.Coral
        Me.btnstock.Location = New System.Drawing.Point(524, 404)
        Me.btnstock.Name = "btnstock"
        Me.btnstock.Size = New System.Drawing.Size(100, 34)
        Me.btnstock.TabIndex = 15
        Me.btnstock.Text = "stock final"
        Me.btnstock.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(105, 421)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 16)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "Label6"
        '
        'quantité
        '
        Me.quantité.HeaderText = "quantité"
        Me.quantité.MinimumWidth = 6
        Me.quantité.Name = "quantité"
        Me.quantité.Width = 125
        '
        'prix
        '
        Me.prix.HeaderText = "prix"
        Me.prix.MinimumWidth = 6
        Me.prix.Name = "prix"
        Me.prix.Width = 125
        '
        'designation
        '
        Me.designation.HeaderText = "designation"
        Me.designation.MinimumWidth = 6
        Me.designation.Name = "designation"
        Me.designation.Width = 125
        '
        'code
        '
        Me.code.HeaderText = "code"
        Me.code.MinimumWidth = 6
        Me.code.Name = "code"
        Me.code.Width = 125
        '
        'dgv
        '
        Me.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.code, Me.designation, Me.prix, Me.quantité})
        Me.dgv.Location = New System.Drawing.Point(376, 168)
        Me.dgv.Name = "dgv"
        Me.dgv.RowHeadersWidth = 51
        Me.dgv.RowTemplate.Height = 24
        Me.dgv.Size = New System.Drawing.Size(412, 221)
        Me.dgv.TabIndex = 13
        '
        'btnaffiche
        '
        Me.btnaffiche.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnaffiche.ForeColor = System.Drawing.Color.Coral
        Me.btnaffiche.Location = New System.Drawing.Point(376, 404)
        Me.btnaffiche.Name = "btnaffiche"
        Me.btnaffiche.Size = New System.Drawing.Size(115, 34)
        Me.btnaffiche.TabIndex = 14
        Me.btnaffiche.Text = "afficher"
        Me.btnaffiche.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(353, 92)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(0, 16)
        Me.Label7.TabIndex = 17
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.btnstock)
        Me.Controls.Add(Me.btnaffiche)
        Me.Controls.Add(Me.dgv)
        Me.Controls.Add(Me.txtqte)
        Me.Controls.Add(Me.txtprix)
        Me.Controls.Add(Me.txtdesi)
        Me.Controls.Add(Me.txtcode)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnajout)
        Me.Controls.Add(Me.annul)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents annul As Button
    Friend WithEvents btnajout As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtcode As TextBox
    Friend WithEvents txtdesi As TextBox
    Friend WithEvents txtprix As TextBox
    Friend WithEvents txtqte As TextBox
    Friend WithEvents btnstock As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents quantité As DataGridViewTextBoxColumn
    Friend WithEvents prix As DataGridViewTextBoxColumn
    Friend WithEvents designation As DataGridViewTextBoxColumn
    Friend WithEvents code As DataGridViewTextBoxColumn
    Friend WithEvents dgv As DataGridView
    Friend WithEvents btnaffiche As Button
    Friend WithEvents Label7 As Label
End Class

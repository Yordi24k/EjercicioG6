Imports System.Text.RegularExpressions

Public Class Form1

    Private Sub btnValidar_Click(sender As Object, e As EventArgs) Handles btnValidar.Click
        Dim input As String = txtExpresion.Text.Replace(" ", "")

        If String.IsNullOrEmpty(input) Then
            lblResultado.Text = "Ingrese una expresión."
            lblResultado.ForeColor = Color.DarkOrange
            Return
        End If
        Dim parser As New Parser(input)
        Try
            If parser.Analizar() Then
                lblResultado.Text = "Expresión Correcta"
                lblResultado.ForeColor = Color.Green
            Else
                lblResultado.Text = "Expresión Incorrecta"
                lblResultado.ForeColor = Color.Red
            End If
        Catch ex As Exception
            lblResultado.Text = "Error: " & ex.Message
            lblResultado.ForeColor = Color.Red
        End Try
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

End Class
Public Class Parser
    Private ReadOnly _input As String
    Private _posicion As Integer = 0
    Private _caracterActual As Char

    Public Sub New(input As String)
        _input = input
        If _input.Length > 0 Then
            _caracterActual = _input(_posicion)
        Else
            _caracterActual = ChrW(0)
        End If
    End Sub
    Private Sub Avanzar()
        _posicion += 1
        If _posicion < _input.Length Then
            _caracterActual = _input(_posicion)
        Else
            _caracterActual = ChrW(0)
        End If
    End Sub
    Private Sub Consumir(caracterEsperado As Char)
        If _caracterActual = caracterEsperado Then
            Avanzar()
        Else
            Throw New Exception($"Se esperaba '{caracterEsperado}' pero se encontró '{_caracterActual}'.")
        End If
    End Sub
    Private Sub Factor()
        If Char.IsLetter(_caracterActual) Then

            While Char.IsLetterOrDigit(_caracterActual)
                Avanzar()
            End While
        ElseIf _caracterActual = "(" Then
            Consumir("(")
            Expresion()
            Consumir(")")
        Else
            Throw New Exception($"Error de sintaxis en el factor: '{_caracterActual}'.")
        End If
    End Sub
    Private Sub Termino()
        Factor()
        While _caracterActual = "*" Or _caracterActual = "/"
            Avanzar()
            Factor()
        End While
    End Sub
    Private Sub Expresion()
        Termino()
        While _caracterActual = "+" Or _caracterActual = "-"
            Avanzar()
            Termino()
        End While
    End Sub

    Public Function Analizar() As Boolean
        If String.IsNullOrEmpty(_input) Then Return False

        Expresion()

        Return _caracterActual = ChrW(0)
    End Function

End Class
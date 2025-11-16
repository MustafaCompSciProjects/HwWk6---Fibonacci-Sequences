Imports System
Imports System.IO.IsolatedStorage
Imports System.Net

Module Program
    Function GetFiboNumbers(ByVal MaxNumber As Integer)
        Dim Num1 As Integer = 0
        Dim Num2 As Integer = 1
        Dim FiboNums As New List(Of Integer)
        FiboNums.Add(1)
        Dim NextNum As Integer

        Do
            NextNum = Num1 + Num2
            Num1 = Num2
            Num2 = NextNum

            FiboNums.Add(NextNum)

        Loop Until NextNum > MaxNumber
        FiboNums.Remove(FiboNums.Last) 'remove the number above MaxNumber

        Return FiboNums

    End Function

    Sub Main(args As String())
        Console.WriteLine("Hello World!")

        Dim FibonacciNumbers As New List(Of Integer)
        Dim EvenFibonacciNumbers As New List(Of Integer)
        Dim Total As Integer = 0

        FibonacciNumbers = GetFiboNumbers(4000000)

        For i As Integer = 0 To FibonacciNumbers.Count - 1
            Console.WriteLine("fibo num " & FibonacciNumbers(i))
            If FibonacciNumbers(i) Mod 2 = 0 Then
                Console.WriteLine("Even fibo nums: " & FibonacciNumbers(i))
                EvenFibonacciNumbers.Add(FibonacciNumbers(i))
            End If
        Next

        For i As Integer = 0 To EvenFibonacciNumbers.Count - 1
            Total += EvenFibonacciNumbers(i)
            Console.WriteLine("Total status: " & Total)
        Next

        Console.WriteLine("The total of the fibonacci numbers from 1 to 4000000 is " & Total)
    End Sub
End Module

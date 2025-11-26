using Prism.Commands;
using Prism.Mvvm;
using SnakeGame.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SnakeGame.ViewModels
{
    internal class MainWndVM: BindableBase

    {
		private bool _continueGame;

		public bool ContinueGame
		{
			get => _continueGame; 
			private set 
			{
				_continueGame = value; 
				RaisePropertyChanged(nameof(ContinueGame));

				if (_continueGame) SnakeGo();

            }

		}

		public List<List<CellVM>> AllCells { get; } = new List<List<CellVM>>();	

		public DelegateCommand StartStopCommand { get; }
		private MoveDerection _currentMoveDerection = MoveDerection.Right;

		private int _rowCount = 10;
		private int _columnCount = 10;

		private Snake _snake;

		public MainWndVM()
		{
			StartStopCommand = new DelegateCommand(()=> ContinueGame = !ContinueGame);

			for (int row = 0; row < _rowCount; row++)
			{
				var rowList = new List<CellVM>();
				for (int column = 0; column < _columnCount; column++)
				{
					var cell = new CellVM(row, column);
					rowList.Add(cell);
				}
				AllCells.Add(rowList);
			}

			_snake = new Snake(AllCells, AllCells[_rowCount / 2][_columnCount/2]);

		}
		private async Task SnakeGo()
		{
			while (ContinueGame)
			{
				await Task.Delay(300);

				try
				{

					_snake.Move(_currentMoveDerection);
				}
				catch (Exception ex)
				{
					ContinueGame = false;
					MessageBox.Show(ex.Message);
				}
			}
		}

	
    }
}

using Prism.Commands;
using Prism.Mvvm;
using SnakeGame.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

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
			}

		}

		public DelegateCommand StartStopCommand { get; }
		private MoveDerection _currentMoveDerection = MoveDerection.Right;

		public MainWndVM()
		{
			StartStopCommand = new DelegateCommand(()=> ContinueGame = !ContinueGame);
		}

	
    }
}

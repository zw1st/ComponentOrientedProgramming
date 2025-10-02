using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentOrientedProgramming;

 public interface IComponentContract
{
	string Id { get; }
	string Name { get; }
	string ComponentType { get; }
	UserControl GetUserControl();
	bool IsAvailable(string name);
}

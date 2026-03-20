using System;

public class Test
{
	public int Mid;
	

	public int MyMid
	{
		get
		{
			retunr Mid;
		}
		set
		{
			if (value < 0 || value > 100)
			{
				Mid = 0;
			}
			else
			{
				Mid = value;
			}
		}
	}

	public int MyFinal
	{
		get 
		{
			return MyFinal;
	}
		set
		{
			if ((value > 0 && (value < 100)
				{
                Final = value;
            }
			else
			{
				MyFinal = 0;
			}
		}

using System;
using SpringGUI;
using UnityEngine;

public class DatePickerExample : MonoBehaviour
{
	public DatePicker DatePicker;

	public Calendar Calendar;

	public void Awake()
	{
		Calendar.onDayClick.AddListener(delegate(DateTime time)
		{
			Debug.Log($"Today is {time.Year}Yeah{time.Month}Month{time.Day}Day");
		});
		Calendar.onMonthClick.AddListener(delegate(DateTime time)
		{
			Debug.Log($"This month is {time.Year}Yeah{time.Month}Month");
		});
		Calendar.onYearClick.AddListener(delegate(DateTime time)
		{
			Debug.Log($"This yeah{time.Year}Yeah");
		});
	}
}

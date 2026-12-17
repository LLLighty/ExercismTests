func leap(year):
	if year % 100 == 0 && year % 400 == 0:
		return true
	elif year % 4 == 0 && year % 100 != 0 && year % 400 != 0:
		return true
	else:
		return false

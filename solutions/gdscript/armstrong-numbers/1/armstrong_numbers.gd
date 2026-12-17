func is_armstrong_number(number):
	var result = 0
	var array = str(number)
	for i in range(array.length()):
		result = result + int(array[i]) ** array.length()
	return result == number
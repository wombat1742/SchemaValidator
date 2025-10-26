
# Syntax reference of Simple Schema Validator Language
simple language for validating key-value structure schemas like json
> this utility in development and can be changed
## keywords
### type definition
- **type** - start of type definition
- **has** - type fields check
- **|** -  type definition block
### addition definition blocks
- **#** - one line comment
- **#>** - start of multiline comment
- **<#** - end of multiline comment

### rule type definitions
- **..** (number) - range of number (used in rule)
- 
### standart types:
- **string**
- **number**
- **boolean**
- **null**
- **array** *(of some type)*
- **object** - (anonymous type)
	 
### type rules
- **matches** string - check string matches given regular expression
- **<, >, <=, >=** (number) - standart compare operators of numbers
- **between** (number) - accepts number range like less..bigger and check less <= number <= bigger
- **is** (any type except types or objects) - check given value equals given type
- **every** (array) - check every object in array matches given rule
- **any** (array) - check any object in array matches given rule
- **not** (boolean or other rule) - negates boolean or rule result
- **and** (boolean or rule) - check both of items is true
- **or** (boolean or rule) - check one of two items is true
	 
### commands - for Message broker 
- **accept** - accept messages which matches given type (by default using pseudotype all)
- **reject** - reject messages which mathes given type (by default using pseudotype nothing)

## Syntax Example
``` 
	#> 
		multiline commentary like this 
	<#
	# commentary

	 type Timestamp is
	 | created_at # any type if not specified
	 | updated_at
	 
	 type Message is
	 | text is string
	 | from is string
	 | timestamps is Timestamp
	 
	 type Resume is 
	 | owner is string
	 | timestamps is Timestamp
	 
	 type Employee is 
	 | name matches "/regular expression/"
	 | IsRequired is boolean and true
	 | age is number and > 50
	 | salary is number and between 10..50
	 | messages is array of Message and any is 
	 || text matches "/other pattern/"
	 || from between 10..40 # <-- parse error 101: type rule mismatch at line 30. please check type defined at line 19
	 || to matches "/to pattern/" # <-- parse error 102: field "to" is not defined in Message (line:19)
	 | resumes is array of Resume and every has
	 || owner matches "/owner pattern/"
	 || experience is number # ignores error 102 cuz used has instead is
	 | supervisor is object has
	 || name is string
	 || salary is number
	 
	 # accept Timestamp, Employee
	  accept all
	  reject Timestamp, Employee

	field is array of Message equals field is array and every is Message
```	  
	 
### TODO: 
- add type inference
- add rule extensions
	 
	 


# I247 Developer Code Test

### Overview

This repository is a small Razor Pages app (.NET 10) that lists countries using the public REST Countries API (`https://restcountries.com`). <br>
The home page shows a table of countries including flag, name, native name, capital, currencies and languages.

---

### Requirements
1. Languages
	- Ensure the UI displays the full list of languages for each country (not just a single language).<br>
	Show languages as a comma-separated list in the table and ensure server-side data binding includes all languages returned by the API.

1. Car driving side
	- Add a column to the table of results showing which side of the road the country drives on.

1. Search / Filter
	- Add a case-insensitive search box that filters countries.
	- Accept a `q` query parameter and apply it on the server in the page model.

1. Paging
	- Add server-side paging using `page` and `pageSize` query parameters. Default `pageSize` should be 10.

---

### Submission
You can either:<br>

   &nbsp;&nbsp;&nbsp;&nbsp;E-mail the zipped solution back to the hiring manager<br>
   &nbsp;&nbsp;&nbsp;&nbsp;or <br>
   &nbsp;&nbsp;&nbsp;&nbsp;Upload to a public git repository and email a link to the hiring manager.<br>

---

<b>   
___---***
  PLEASE DO NOT FORK THE REPOSITORY AS THIS WILL ALLOW OTHERS TO SEE YOUR SOLUTION TO THE TASK
***---___
</b>

---

Good luck.

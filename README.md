These are exercises that were made to learn and practice manipulating files in C#.

## 1. Manipulating Files
This is a practice project, used for learning how to read, write and append information in a file, as well as create directories and how to avoid possible errors.  
  
## 2. Library  
This program simulates a very basic library system, registering books by Title, Author and Category.  
Before anything appears on screen, the program will try to read the file `C:\Files\library.csv` and load any information from it.  
If the file does not exist, the program will automatically create the directory and file.  
Afterwards, a menu will appear on screen with various options:
* Create a new book
* List all registered books
* Edit an already registered book
* Remove an already registered book
* Exit Program
  
On exiting the program, all information on registered books will be saved in the same file as mentioned above.
  
### Cenário
* Cria uma classe de livro com titulo, autor e categoria.  
* Crie uma estrutura de lista na classe Program para gerenciar as possíveis operações com livros (CRUD).  
* Antes do programa ser encerrado, o programa devera salvar esta lista em um arquivo.  
* Ao iniciar o programa, devera ser verificado se existe livros cadastrados. Caso sim, carregue os livros de volta para a lista.

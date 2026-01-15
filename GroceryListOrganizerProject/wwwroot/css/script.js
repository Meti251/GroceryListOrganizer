document.addEventListener('DOMContentLoaded', () => {
    
    const groceryInput = document.getElementById('groceryItem');
    const addItemButton = document.getElementById('addItemButton');
    const toGetList = document.getElementById('toGetList');
    const haveList = document.getElementById('haveList');
    const clearListButton = document.getElementById('clearListButton');
    
    addItemButton.addEventListener('click', () => {
        console.log('Add Item button clicked');
        const itemText = groceryInput.value.trim();
    
        if (itemText !== '') {
            const listItem = document.createElement('li');
            listItem.textContent = itemText;
    
            // Add 'Got It' button to move item to the 'Things I Have' list
            const gotItButton = document.createElement('button');
            gotItButton.textContent = 'Got It';
            gotItButton.addEventListener('click', () => {
                moveItemToHaveList(listItem);
            });
    
            listItem.appendChild(gotItButton);
            toGetList.appendChild(listItem);
    
            groceryInput.value = '';  // Clear the input field
        }
    });
    
    // Function to move item to 'Things I Have' list
    function moveItemToHaveList(item) {
        item.removeChild(item.lastChild);  // Remove the 'Got It' button
    
        const removeButton = document.createElement('button');
        removeButton.textContent = 'Remove';
        removeButton.addEventListener('click', () => {
            item.remove();
        });
    
        item.appendChild(removeButton);
        haveList.appendChild(item);
    }
    
    // Clear both lists
    clearListButton.addEventListener('click', () => {
        toGetList.innerHTML = '';
        haveList.innerHTML = '';
    });
    });
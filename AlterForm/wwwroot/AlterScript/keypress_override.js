function preventer(id, key_name) 
{    
    var formObj = document.getElementById(id);    
    formObj.addEventListener('keydown', function (event) 
    {    
        if (event.key == key_name) 
        {       
            event.preventDefault();      
            return false;        
        }    
    });
}
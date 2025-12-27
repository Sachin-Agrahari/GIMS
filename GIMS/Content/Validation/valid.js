 function ValidateNmber(obj, evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            /*First decimal allowed*/
            if (charCode == 46 && isDecimal) {
                isDecimal = false;
                return true;
            }
            /*Dont allow more*/
            else if (charCode == 46 && !isDecimal) {
                return false;
            }
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            else {
                isDecimal = true;
                return true;
            }
            //|| !isSubmit
        }
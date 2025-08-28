# RSAEncryptionDecryption
Winforms App to Encrypt and Decrypt Text using a RSA private and public key.
**Keys are created by OpenSSL**
openssl genrsa -out private.pem 2048
openssl rsa -in private.pem -out public.pem -outform PEM -pubout

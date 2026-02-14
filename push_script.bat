@echo off
git init
git add .
git commit -m "Apple-style UI Redesign"
git branch -M main
git remote remove origin
git remote add origin "https://github.com/chanakiya03/-hospital-appointments.git"
git push -u origin main

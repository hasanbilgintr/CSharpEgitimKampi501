using CSharpEgitimKampi501.Connection;
using CSharpEgitimKampi501.Dtos;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi501
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            string query1 = "Select  count(*) from TblProduct";
            var count = await Connection.Connection.GetConnection().QueryFirstOrDefaultAsync<int>(query1);
            lblTotalCount.Text = count.ToString();

            string query2 = "Select ProductName From TblProduct Where ProductPrice=(Select Max(ProductPrice) From TblProduct)";
            var maxPriceProductName = await Connection.Connection.GetConnection().QueryFirstOrDefaultAsync<string>(query2);
            lblMaxPrice.Text = maxPriceProductName.ToString();

            string query3 = "Select Count(Distinct(ProductCategory)) From TblProduct";
            var disctinctProductCount = await Connection.Connection.GetConnection().QueryFirstOrDefaultAsync<int>(query3);
            lblTotalCategory.Text = disctinctProductCount.ToString();
        }

        private async void btnList_Click(object sender, EventArgs e)
        {
            string query = "Select * from TblProduct";
            var values = await Connection.Connection.GetConnection().QueryAsync<ResultProductDto>(query);
            dataGridView1.DataSource = values;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "insert into TblProduct (ProductName, ProductStock, ProductPrice, ProductCategory) values (@productName, @productStock, @productPrice, @productCategory)";
            var parameters = new DynamicParameters();
            parameters.Add("@productName", txtName.Text);
            parameters.Add("@productStock", txtStock.Text);
            parameters.Add("@productPrice", txtPrice.Text);
            parameters.Add("@productCategory", txtCategory.Text);
            await Connection.Connection.GetConnection().ExecuteAsync(query, parameters);
            MessageBox.Show("Ekleme İşlemi Başarılı");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "Delete From TblProduct Where ProductId=@productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productId", txtId.Text);
            await Connection.Connection.GetConnection().ExecuteAsync(query, parameters);
            MessageBox.Show("Kitap Silme İşlemi Başarılı");
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            string query = "Update TblProduct Set ProductName=@productName, productPrice=@productPrice,ProductStock = @productStock, ProductCategory = @productCategory where ProductId = @productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productName", txtName.Text);
            parameters.Add("@productStock", txtStock.Text);
            parameters.Add("@productPrice", txtPrice.Text);
            parameters.Add("@productCategory", txtCategory.Text);
            parameters.Add("@productId", txtId.Text);
            await Connection.Connection.GetConnection().ExecuteAsync(query, parameters);
            MessageBox.Show("Güncelleme İşlemi Başarılı Bir Şekilde Yapıldı", "Güncelleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnGetById_Click(object sender, EventArgs e)
        {
            string query = "Select * from TblProduct where ProductId=@productId";
            var parameters = new DynamicParameters();
            parameters.Add("@productId", int.Parse(txtId.Text));
            var values = await Connection.Connection.GetConnection().QueryAsync<ResultProductDto>(query, parameters);
            dataGridView1.DataSource = values;
        }

        private void lblTotalCount_Click(object sender, EventArgs e)
        {

        }
    }
}

/*
 Dapper Paketi eklenmesi için Ana klasöre yada o katmana Manage Nuget Packages ten browse geçip Dapper yazıp ilkini indirip kurduk
 asenkron çalışması için asyn vs..
 
 */

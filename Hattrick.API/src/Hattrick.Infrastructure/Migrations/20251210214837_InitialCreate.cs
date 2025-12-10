using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hattrick.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsoCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    FlagUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Managers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Titles = table.Column<List<string>>(type: "text[]", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    currentClubId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Managers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Managers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                    IsUsed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "FlagUrl", "IsoCode", "Name" },
                values: new object[,]
                {
                    { "019e3f84-dddb-422a-b4bb-bc4a3dbdb7ef", "flags/gg.svg", "GG", "Guernsey" },
                    { "02294947-53f3-41a5-a2da-58d9f29bc72b", "flags/tg.svg", "TG", "Togo" },
                    { "024e5b6b-08fd-4ac5-b9eb-d7f4a9456f9e", "flags/gt.svg", "GT", "Guatemala" },
                    { "055a266b-cc05-4e69-bfe5-c20ae2084759", "flags/um.svg", "UM", "United States Minor Outlying Islands" },
                    { "057baf85-4504-4b11-b49a-42037ee4f754", "flags/mq.svg", "MQ", "Martinique" },
                    { "07002037-6c1f-4755-90a1-83d042dccfbb", "flags/pf.svg", "PF", "French Polynesia" },
                    { "072c13ff-3189-4fc1-8a93-d85d32009817", "flags/il.svg", "IL", "Israel" },
                    { "08402034-dade-4f15-b30c-ff0c1a167b6b", "flags/cc.svg", "CC", "Cocos (Keeling) Islands" },
                    { "086ca109-2ba6-4d6b-b7c3-9a8a5aa4ad77", "flags/ki.svg", "KI", "Kiribati" },
                    { "0a113c54-73b4-4b15-81e3-f26b9596b5e6", "flags/bh.svg", "BH", "Bahrain" },
                    { "0a6869a3-3a63-4cb3-b3e4-1841fc45509e", "flags/tj.svg", "TJ", "Tajikistan" },
                    { "0ac14cd1-a965-43a4-91ed-d69089fc1807", "flags/is.svg", "IS", "Iceland" },
                    { "0b36b965-49e0-4bc9-a7a8-ccb04aa81b4e", "flags/tf.svg", "TF", "French Southern Territories" },
                    { "0b8fc1e8-08a8-48ad-a820-ab651df2f683", "flags/by.svg", "BY", "Belarus" },
                    { "0bee38c1-0dd8-4c92-8648-ac7784f6e70b", "flags/to.svg", "TO", "Tonga" },
                    { "0c9dcda9-0d2f-4a9e-9a71-d1d2d8fa41ca", "flags/sv.svg", "SV", "El Salvador" },
                    { "0ea7744a-20dd-4c2b-b710-99e9ec535004", "flags/dj.svg", "DJ", "Djibouti" },
                    { "10bfb321-a38a-4aef-960b-5d09a98316d5", "flags/mg.svg", "MG", "Madagascar" },
                    { "110deda4-7d31-469c-bcc9-b526ab03d8a1", "flags/mn.svg", "MN", "Mongolia" },
                    { "114cf883-69cf-4a22-a5b4-3bf3ce069f90", "flags/sb.svg", "SB", "Solomon Islands" },
                    { "115d8d15-3887-47f6-9798-2b32816ac856", "flags/gw.svg", "GW", "Guinea-Bissau" },
                    { "127668c7-70ce-45ad-a232-5ea52ed3f688", "flags/vc.svg", "VC", "Saint Vincent and the Grenadines" },
                    { "12dae9d4-a93f-4ac6-8d84-2af593ef2475", "flags/gp.svg", "GP", "Guadeloupe" },
                    { "13018e5d-345b-4c7f-b9d7-134dfab6b5d9", "flags/im.svg", "IM", "Isle of Man" },
                    { "130975fa-8716-44fe-b7b8-6c5a4618bf07", "flags/vg.svg", "VG", "Virgin Islands (British)" },
                    { "13a90c6f-c655-4a5c-8c56-ac732a994b81", "flags/aq.svg", "AQ", "Antarctica" },
                    { "13cbed90-0386-48dc-a218-7f28fd4a9123", "flags/lk.svg", "LK", "Sri Lanka" },
                    { "13db70f7-afd5-49d5-a81c-3d380e7890c2", "flags/na.svg", "NA", "Namibia" },
                    { "1563adb4-420b-49a8-b117-3433953fd5ff", "flags/am.svg", "AM", "Armenia" },
                    { "15c67521-ce70-4970-9d98-3ce127ca6233", "flags/sr.svg", "SR", "Suriname" },
                    { "182e3a82-ed69-4e0a-a991-27c115749a8e", "flags/af.svg", "AF", "Afghanistan" },
                    { "18912831-7947-4fc9-9984-88bc7f9129f5", "flags/bf.svg", "BF", "Burkina Faso" },
                    { "18eb2894-2fbf-4577-b4fe-584416cc226d", "flags/ie.svg", "IE", "Ireland" },
                    { "1919de9c-a3dd-4f8b-a0bb-699e54c79655", "flags/pl.svg", "PL", "Poland" },
                    { "19dbce5e-752d-443e-a6a4-445ef67471e7", "flags/it.svg", "IT", "Italy" },
                    { "1b9933db-7691-4757-95c8-b34df6276141", "flags/br.svg", "BR", "Brazil" },
                    { "1c11661c-8658-47fb-9ce3-b3b4497caa16", "flags/sd.svg", "SD", "Sudan" },
                    { "203300bb-5736-434d-9bf9-3abf4abe9dc6", "flags/sc.svg", "SC", "Seychelles" },
                    { "20c3025c-e59d-49a1-80ef-16eb0c5db42e", "flags/cl.svg", "CL", "Chile" },
                    { "21689842-c292-4e42-b23c-9258dcd7f81a", "flags/kg.svg", "KG", "Kyrgyzstan" },
                    { "21fe3464-3333-4bff-96c8-e4f7954a8a57", "flags/tc.svg", "TC", "Turks and Caicos Islands" },
                    { "2303c7de-3bbe-4a0f-a058-8a7440de1972", "flags/ge.svg", "GE", "Georgia" },
                    { "27f239e4-8eaf-44ac-9fdb-ed5df43fcbd0", "flags/vn.svg", "VN", "Vietnam" },
                    { "294321f6-58e8-4fb1-9b07-d30dbc5d67bb", "flags/mo.svg", "MO", "Macao" },
                    { "2aa8b150-fa18-4675-9a2d-e2dea09d02e9", "flags/gq.svg", "GQ", "Equatorial Guinea" },
                    { "2bc5f1c9-1583-4349-999c-065e68abeb37", "flags/sm.svg", "SM", "San Marino" },
                    { "2be9e2eb-b08e-4fa5-803a-68f7670e1967", "flags/tz.svg", "TZ", "Tanzania" },
                    { "2c29966b-3a1d-4d91-9b93-a1b010e32c09", "flags/nr.svg", "NR", "Nauru" },
                    { "2cafc5a3-0d00-4d64-a3f3-65d9bcdbc733", "flags/sj.svg", "SJ", "Svalbard and Jan Mayen" },
                    { "2de4bd78-3d33-4976-bdb3-e616683f70f2", "flags/gr.svg", "GR", "Greece" },
                    { "34576daf-9d58-41ef-b145-b86c6ec47464", "flags/zw.svg", "ZW", "Zimbabwe" },
                    { "3666f9da-6e1d-4e8a-81a3-14983729701a", "flags/dk.svg", "DK", "Denmark" },
                    { "371efddd-9341-496b-83b0-72254ff45af5", "flags/ag.svg", "AG", "Antigua and Barbuda" },
                    { "38900017-8fcf-41b9-9dfa-bf8b4b4f10fa", "flags/ni.svg", "NI", "Nicaragua" },
                    { "39f98ccb-2f65-4450-9867-12e4d3077246", "flags/lt.svg", "LT", "Lithuania" },
                    { "3ab6ead2-fdd7-405a-9c88-488e1d5e5791", "flags/ru.svg", "RU", "Russia" },
                    { "3acf53bc-7e06-4371-88b6-7fbaaae3120e", "flags/mu.svg", "MU", "Mauritius" },
                    { "3b09d214-ada3-4a41-a5fc-9e51c6a5e991", "flags/cd.svg", "CD", "Congo (Democratic Republic)" },
                    { "406f1188-d836-45cb-b1fe-5e79409c48d2", "flags/tt.svg", "TT", "Trinidad and Tobago" },
                    { "40b3461b-a96c-432d-833e-5cb269922890", "flags/la.svg", "LA", "Lao People's Democratic Republic" },
                    { "4114f864-f178-428e-9781-48797f865eb2", "flags/fk.svg", "FK", "Falkland Islands" },
                    { "413be35c-9fde-43ec-8cbe-1993a4195298", "flags/ma.svg", "MA", "Morocco" },
                    { "41e45d26-0c05-426d-bf4b-0f342775399f", "flags/bq.svg", "BQ", "Bonaire, Sint Eustatius and Saba" },
                    { "421e5d39-f2c2-4d55-8e64-2f460aac95bd", "flags/ne.svg", "NE", "Niger" },
                    { "437ce9ca-2f8d-4012-a079-ee7bb3e7969b", "flags/cn.svg", "CN", "China" },
                    { "43bab2e9-5bb7-49d5-803d-9a23df1b2c2d", "flags/al.svg", "AL", "Albania" },
                    { "44099a5c-80fb-45d1-8f7a-cfce958812e5", "flags/bv.svg", "BV", "Bouvet Island" },
                    { "4416319c-e91b-489a-b301-898a2a6d7399", "flags/sk.svg", "SK", "Slovakia" },
                    { "44d9f60f-eed2-4bf9-95e9-1cef588529c9", "flags/be.svg", "BE", "Belgium" },
                    { "46b594ef-e304-43a1-9968-d6a8f05d98e6", "flags/ir.svg", "IR", "Iran" },
                    { "472360a6-688e-49ef-9072-5c98e0cebc6f", "flags/sl.svg", "SL", "Sierra Leone" },
                    { "4b157b23-ae56-47da-914e-70e828bb0d4b", "flags/lr.svg", "LR", "Liberia" },
                    { "4b51df46-45bb-43e4-bf67-7c3feccb4971", "flags/mw.svg", "MW", "Malawi" },
                    { "4b8ebeee-3707-4512-9950-cbaf1c8f7964", "flags/ye.svg", "YE", "Yemen" },
                    { "4cfd9e53-eb58-4358-9de8-99449d2a6e50", "flags/fi.svg", "FI", "Finland" },
                    { "4dbcf739-f21b-4e7c-a329-4d7e7d158f38", "flags/eh.svg", "EH", "Western Sahara" },
                    { "51e929cd-608f-4c5c-a00d-ebbf42c3eb1e", "flags/gb.svg", "GB", "United Kingdom" },
                    { "51ee3d80-4514-4542-9b11-3ae613332d91", "flags/fr.svg", "FR", "France" },
                    { "52c0f800-dfff-4796-ab8d-549a226797a5", "flags/ms.svg", "MS", "Montserrat" },
                    { "547bbab4-33ea-4969-90fe-e12010c0b6fa", "flags/sa.svg", "SA", "Saudi Arabia" },
                    { "54bcf0de-b8f5-437d-91bf-4f91a26ec77d", "flags/hu.svg", "HU", "Hungary" },
                    { "55ebeb3d-f6a5-4392-81bb-b2056c3d11bc", "flags/tv.svg", "TV", "Tuvalu" },
                    { "564961e9-8895-40b3-86c1-6f4e73e8cf3b", "flags/cx.svg", "CX", "Christmas Island" },
                    { "565dd1fe-200c-486f-bea1-a659e90fc071", "flags/ng.svg", "NG", "Nigeria" },
                    { "56cb220a-530e-47bc-8251-d9e36fce784c", "flags/ad.svg", "AD", "Andorra" },
                    { "58dbd644-600b-4110-b2f7-2dd6c2889c67", "flags/gy.svg", "GY", "Guyana" },
                    { "595e8537-8fce-483d-8230-3661d42c6ac5", "flags/ar.svg", "AR", "Argentina" },
                    { "5acbc159-c0ff-4f0b-a9b0-d0345f57f60a", "flags/me.svg", "ME", "Montenegro" },
                    { "5acef974-4368-482d-a60e-5541c0d094d9", "flags/pm.svg", "PM", "Saint Pierre and Miquelon" },
                    { "5ba5bc77-07dc-4dca-9292-928c6906257d", "flags/my.svg", "MY", "Malaysia" },
                    { "5cfb6161-3519-4920-a055-046f6b26f99b", "flags/ls.svg", "LS", "Lesotho" },
                    { "5d97abf5-60a1-4d4d-aae0-7e72eb49b89a", "flags/bd.svg", "BD", "Bangladesh" },
                    { "5e222691-e493-4892-8eed-f47c5bb6cc04", "flags/ml.svg", "ML", "Mali" },
                    { "5e4a99a3-3f04-42c0-805e-5626833c557c", "flags/hk.svg", "HK", "Hong Kong" },
                    { "5f00c440-eaa8-45e2-bec7-30b313a30b94", "flags/bi.svg", "BI", "Burundi" },
                    { "602cc23b-f5d8-40de-b2b9-a3e948d6aad6", "flags/mv.svg", "MV", "Maldives" },
                    { "604cc0bc-a5f9-4a2b-93d2-ce7b16d96545", "flags/sx.svg", "SX", "Sint Maarten" },
                    { "617e65ba-0ae1-4e0b-93d2-6809803b0015", "flags/pw.svg", "PW", "Palau" },
                    { "62b58c3c-4baf-4592-b71c-daeda390958b", "flags/et.svg", "ET", "Ethiopia" },
                    { "6404dece-9f3d-448a-b8db-65c6abfffc11", "flags/jp.svg", "JP", "Japan" },
                    { "6415b271-62ea-410d-9052-b173da3d6c02", "flags/gb.svg", "GB", "Scotland" },
                    { "64919e9e-9281-4d5d-867f-6e2cd6585d03", "flags/gi.svg", "GI", "Gibraltar" },
                    { "64db1cba-55aa-42fa-83cc-34275aa7147d", "flags/az.svg", "AZ", "Azerbaijan" },
                    { "65a2fe81-720b-4738-baa0-6af686255768", "flags/cv.svg", "CV", "Cape Verde" },
                    { "6636673a-67cc-4753-bac2-f552ca9c3768", "flags/er.svg", "ER", "Eritrea" },
                    { "66f465af-c0e2-40df-85c3-fcb6589d5aa5", "flags/re.svg", "RE", "Réunion" },
                    { "6764d5ec-3e46-422f-abb6-6b9022c4e1d3", "flags/cf.svg", "CF", "Central African Republic" },
                    { "69d21aa2-619b-4f3d-8a6c-ef2c70fddccf", "flags/va.svg", "VA", "Vatican City" },
                    { "6ce5c873-94ae-470d-ade7-bedb77eb55fb", "flags/gm.svg", "GM", "Gambia" },
                    { "6ddf224e-a12e-469f-b1b6-8ee5dc2e4ccb", "flags/pt.svg", "PT", "Portugal" },
                    { "6e900abf-ff6e-499e-a43a-64eb90ebe73c", "flags/at.svg", "AT", "Austria" },
                    { "70faa8ee-fb9b-4f43-afab-b7f299917eee", "flags/bo.svg", "BO", "Bolivia" },
                    { "775e1596-5dbd-43b0-9751-bab50b25d0be", "flags/bw.svg", "BW", "Botswana" },
                    { "776f610c-c350-44e0-8809-878682b615b9", "flags/cw.svg", "CW", "Curaçao" },
                    { "7891960e-54b5-41a9-9a19-f3e5c8cbf067", "flags/si.svg", "SI", "Slovenia" },
                    { "789de960-ef8f-4716-bf73-8517ac3a3103", "flags/ee.svg", "EE", "Estonia" },
                    { "79012a92-9b15-4b3d-97ca-bc4e7d995c4c", "flags/sn.svg", "SN", "Senegal" },
                    { "79445597-c0cd-4ace-8612-4b50b2ecd589", "flags/gb.svg", "GB", "Wales" },
                    { "794a920f-1a16-4907-8aa8-e5ebb3292f60", "flags/tm.svg", "TM", "Turkmenistan" },
                    { "7ac189d0-d8a7-4a66-8c05-af15be2428df", "flags/bj.svg", "BJ", "Benin" },
                    { "7b8850c7-a57e-4bb8-9aa6-1e392f1466c2", "flags/gd.svg", "GD", "Grenada" },
                    { "7d31779a-a417-457f-a62e-636840dfa84d", "flags/mm.svg", "MM", "Myanmar" },
                    { "7f80a545-65d6-42db-b968-f6df1c19c2c3", "flags/nc.svg", "NC", "New Caledonia" },
                    { "801221b4-e523-4afb-b8ff-137dc8b8d215", "flags/de.svg", "DE", "Germany" },
                    { "815b8c04-71ff-43d6-b767-9834c8b4c6ba", "flags/gh.svg", "GH", "Ghana" },
                    { "82809f68-62e3-4df7-b755-0be5197a8c61", "flags/mh.svg", "MH", "Marshall Islands" },
                    { "829c2505-4c41-41af-aed6-85bdb0fbcfc6", "flags/je.svg", "JE", "Jersey" },
                    { "83dcde8e-1365-4879-bfc9-55a5353423e6", "flags/md.svg", "MD", "Moldova" },
                    { "855d6fc4-f4d0-4dbe-a6fa-fa2a99046048", "flags/pr.svg", "PR", "Puerto Rico" },
                    { "8642b382-3c70-4217-b72a-e16f71c06e00", "flags/gn.svg", "GN", "Guinea" },
                    { "8841ceed-d281-4bfa-a8a6-ec74020f2e3f", "flags/tn.svg", "TN", "Tunisia" },
                    { "8a7b5081-8c16-4f55-8650-d172c83841d2", "flags/bs.svg", "BS", "Bahamas" },
                    { "8c107c0f-1558-40d6-807f-92ddbcfbc98f", "flags/rs.svg", "RS", "Serbia" },
                    { "8cdd9068-14a4-45dc-a380-63a36d9ce72f", "flags/jo.svg", "JO", "Jordan" },
                    { "8e070b8f-946f-4fff-9219-4900416e2e16", "flags/ck.svg", "CK", "Cook Islands" },
                    { "8e3f216f-d864-4f1c-87d0-1e2fe753370e", "flags/gf.svg", "GF", "French Guiana" },
                    { "8e636b5b-4325-4542-a24a-7b97bc41604a", "flags/kh.svg", "KH", "Cambodia" },
                    { "8ec03e35-500a-4150-8f4a-8b12fcc16b60", "flags/py.svg", "PY", "Paraguay" },
                    { "90c8b4f1-f568-4dca-846a-d6551a82c35e", "flags/tk.svg", "TK", "Tokelau" },
                    { "9156542b-16b8-42f7-b44a-85b2e6223d43", "flags/np.svg", "NP", "Nepal" },
                    { "928b1925-abba-4353-b296-c4037fab6339", "flags/ke.svg", "KE", "Kenya" },
                    { "930e0666-3e69-44c8-af20-18559b073ea2", "flags/mx.svg", "MX", "Mexico" },
                    { "9349ee34-4a57-492b-bbb6-f9d82cf0bd0f", "flags/sg.svg", "SG", "Singapore" },
                    { "941d8ded-8913-4c49-b52d-ee3fa030ac8d", "flags/bz.svg", "BZ", "Belize" },
                    { "94833413-a327-4900-a4e9-f418e5fc8375", "flags/li.svg", "LI", "Liechtenstein" },
                    { "94b009a8-3814-40a3-9a23-3668bbc42d33", "flags/kp.svg", "KP", "North Korea" },
                    { "96601f70-b8a5-4fbe-8d11-7759df87a1fa", "flags/gb.svg", "GB", "Northern Ireland" },
                    { "96732473-4777-4c27-b8e9-1896f8d18ad1", "flags/gs.svg", "GS", "South Georgia" },
                    { "9776b172-f805-4cd2-8ab9-0f45d636b3d3", "flags/bt.svg", "BT", "Bhutan" },
                    { "98c7b687-9e6e-4ebc-8c31-e7bc5fd54145", "flags/uz.svg", "UZ", "Uzbekistan" },
                    { "99a02a0c-18ac-4f2c-acec-fe3e69c339e5", "flags/mk.svg", "MK", "North Macedonia" },
                    { "9b5d348f-2330-40f4-b246-3887c64d140f", "flags/ug.svg", "UG", "Uganda" },
                    { "9bc50f7b-8b6a-4cdb-a5c0-96a60299727c", "flags/ps.svg", "PS", "Palestine" },
                    { "9c7faa92-1c74-41ae-b06e-73612127a12e", "flags/vi.svg", "VI", "Virgin Islands (U.S.)" },
                    { "9cb3c7f2-05d3-4d06-9a81-efede973dba0", "flags/lc.svg", "LC", "Saint Lucia" },
                    { "9cdf7a91-3d58-427d-a83a-5277fc7d2857", "flags/wf.svg", "WF", "Wallis and Futuna" },
                    { "9d39cb83-6ae5-4575-9674-5b0d5f071797", "flags/nz.svg", "NZ", "New Zealand" },
                    { "9d63569b-112d-4b64-959b-83f5535673cb", "flags/in.svg", "IN", "India" },
                    { "9f458ac0-caad-4ac6-bec8-0b205ccc7cf5", "flags/bl.svg", "BL", "Saint Barthélemy" },
                    { "a1f449fc-0a88-47c0-8009-e8dceadaf6f3", "flags/kw.svg", "KW", "Kuwait" },
                    { "a238c791-6bd0-4a65-a31e-e92a948225cc", "flags/cz.svg", "CZ", "Czech Republic" },
                    { "a253d6b9-8ac9-4b97-8577-ffbf2177a676", "flags/vu.svg", "VU", "Vanuatu" },
                    { "a2abfd7e-c376-420c-91c6-a1eab7867f86", "flags/mt.svg", "MT", "Malta" },
                    { "a464ffba-1df8-40f1-9ecf-826318c2d2ae", "flags/hm.svg", "HM", "Heard Island and McDonald Islands" },
                    { "a5bcdf03-8a49-477e-8783-e6b5bf385ad8", "flags/ve.svg", "VE", "Venezuela" },
                    { "a6777a4b-8f9c-454a-9a1b-4240215b6205", "flags/tw.svg", "TW", "Taiwan" },
                    { "a6b1eabe-6492-4a18-a1fa-5270553fa462", "flags/st.svg", "ST", "Sao Tome and Principe" },
                    { "a7afd10c-775a-4a0b-91af-0288dee5de09", "flags/ga.svg", "GA", "Gabon" },
                    { "a7b3f027-d3f1-4db7-8038-7d176a41eba3", "flags/ci.svg", "CI", "Côte d'Ivoire" },
                    { "a7f9ee1e-6a12-4630-b3cb-82914699c6a2", "flags/om.svg", "OM", "Oman" },
                    { "a85af032-0f2f-4ed0-817c-4a8e498aabf9", "flags/eg.svg", "EG", "Egypt" },
                    { "a8aedf52-a11d-456e-a43a-daeb0b2016ca", "flags/ly.svg", "LY", "Libya" },
                    { "a94cd35b-c486-4150-b894-56eecf6fa527", "flags/qa.svg", "QA", "Qatar" },
                    { "a9815df9-8b9d-4f70-b5d2-ebce309f5ad6", "flags/ae.svg", "AE", "United Arab Emirates" },
                    { "a98efd7b-f062-47d2-970f-b911bce1c628", "flags/rw.svg", "RW", "Rwanda" },
                    { "ac7726f8-21a6-4dcb-b5d4-af809692a7a2", "flags/bm.svg", "BM", "Bermuda" },
                    { "acc29054-09d5-4e45-a97f-9815b8711793", "flags/cu.svg", "CU", "Cuba" },
                    { "adad664f-d974-495a-89ed-629434a85f87", "flags/as.svg", "AS", "American Samoa" },
                    { "adb2ade4-227f-44f6-99d0-202d6cc55638", "flags/gu.svg", "GU", "Guam" },
                    { "adf741ca-c687-42ed-af12-e74c7f6c459c", "flags/dz.svg", "DZ", "Algeria" },
                    { "ae39ec24-adb7-4040-9fe2-792cff9a8cf9", "flags/nl.svg", "NL", "Netherlands" },
                    { "b23c1bb3-f488-4e85-ae8d-45c9605ba81f", "flags/uy.svg", "UY", "Uruguay" },
                    { "b31e606d-9f40-4779-8d59-6456114c904a", "flags/ba.svg", "BA", "Bosnia and Herzegovina" },
                    { "b4c2ffb6-8ec6-4d20-858d-dc66fbe858c7", "flags/fj.svg", "FJ", "Fiji" },
                    { "b8d41d44-3f63-40ea-ba79-9dec4fcacfd7", "flags/th.svg", "TH", "Thailand" },
                    { "b9b0b1b3-270a-4c77-b184-6a30006cdb8e", "flags/sz.svg", "SZ", "Eswatini" },
                    { "ba4e9157-79ee-49df-842f-004c7babb503", "flags/ax.svg", "AX", "Åland Islands" },
                    { "bb321f59-4540-4512-884f-9c3cabe5e339", "flags/iq.svg", "IQ", "Iraq" },
                    { "bebc42b9-49e5-4cfb-a2eb-ce78bb38eea1", "flags/aw.svg", "AW", "Aruba" },
                    { "bf6c002b-c321-45a9-a593-bc63341fe3ba", "flags/pe.svg", "PE", "Peru" },
                    { "c00bb6a2-cfca-4186-b842-e34daa6dd488", "flags/ec.svg", "EC", "Ecuador" },
                    { "c03e1663-0eec-4245-a3fc-9f05b41e84dc", "flags/fm.svg", "FM", "Micronesia" },
                    { "c39c2902-4762-48ac-84a3-2634fd546bf1", "flags/tr.svg", "TR", "Turkey" },
                    { "c4814ed2-dce7-40af-a44e-6ef4737da208", "flags/fo.svg", "FO", "Faroe Islands" },
                    { "c512653d-82c4-46fe-ab87-56db962403b5", "flags/ao.svg", "AO", "Angola" },
                    { "c6410da0-ca11-4cdc-bb43-cf5f575ceba9", "flags/pg.svg", "PG", "Papua New Guinea" },
                    { "c675ccf4-c87d-489b-b4a5-d9051459b7f2", "flags/gl.svg", "GL", "Greenland" },
                    { "c737a634-9870-41f0-b3eb-57197d73fb3f", "flags/no.svg", "NO", "Norway" },
                    { "c777f964-528f-474f-9b5b-4fefc344014d", "flags/bb.svg", "BB", "Barbados" },
                    { "c81b2359-363c-4379-9801-5d83d5fec9bf", "flags/ht.svg", "HT", "Haiti" },
                    { "c8c8fa2c-e55e-4fe1-8052-6304b13af6ae", "flags/hr.svg", "HR", "Croatia" },
                    { "c983be9b-2791-4c7f-8f30-e133de2fc4e3", "flags/kr.svg", "KR", "South Korea" },
                    { "ca16b199-de05-4fe5-8549-5bffeac110d6", "flags/ph.svg", "PH", "Philippines" },
                    { "ce2403c8-bf39-4a32-a687-a3cfd1bb7612", "flags/au.svg", "AU", "Australia" },
                    { "cfb46e81-c824-4a10-a65a-7b60374888df", "flags/ca.svg", "CA", "Canada" },
                    { "cff5a5c1-3ac4-451b-867f-54f5542dae1d", "flags/lu.svg", "LU", "Luxembourg" },
                    { "d0bfacc7-681d-4aac-a6f5-5a4919e757f8", "flags/tl.svg", "TL", "Timor-Leste" },
                    { "d2feb916-4b73-478f-8c4b-fdd3a0799eb8", "flags/kn.svg", "KN", "Saint Kitts and Nevis" },
                    { "d6710ded-eca0-4151-9de7-790dc172f393", "flags/mc.svg", "MC", "Monaco" },
                    { "d6c29fbd-680b-4dc1-a718-94bc8a169ec9", "flags/pn.svg", "PN", "Pitcairn" },
                    { "d75626cc-222c-4f84-89aa-d76767eb90ac", "flags/mf.svg", "MF", "Saint Martin" },
                    { "d7ddd83b-64a7-4559-bd4c-31ac26266d88", "flags/pk.svg", "PK", "Pakistan" },
                    { "d8c90089-4581-43cf-bcbc-08690972b845", "flags/pa.svg", "PA", "Panama" },
                    { "dbcf5c6c-4daa-4074-b0ec-70adb48f23d9", "flags/cy.svg", "CY", "Cyprus" },
                    { "de398476-82e9-4a1e-b92b-d388cd669b88", "flags/lb.svg", "LB", "Lebanon" },
                    { "def092b5-0582-4838-aef2-f3c648163bc0", "flags/yt.svg", "YT", "Mayotte" },
                    { "dfca96a0-d778-4532-9bd7-92a9c14372e3", "flags/hn.svg", "HN", "Honduras" },
                    { "e00d8796-8b2a-4dc8-b436-d6870474bcc2", "flags/ss.svg", "SS", "South Sudan" },
                    { "e10c3f5f-8cee-43c8-b16d-ee65aaac23ab", "flags/nu.svg", "NU", "Niue" },
                    { "e27ccb65-10f0-408f-8afe-2943e9dbbb7c", "flags/mr.svg", "MR", "Mauritania" },
                    { "e2856cf8-7434-4d88-9232-c67948c4712d", "flags/so.svg", "SO", "Somalia" },
                    { "e294d309-943c-49e6-bd9e-a7187e7a095f", "flags/nf.svg", "NF", "Norfolk Island" },
                    { "e3109655-002f-4120-be5a-0958414c4bbf", "flags/za.svg", "ZA", "South Africa" },
                    { "e4645b0a-60f5-4bca-944e-c63af070fdb5", "flags/bg.svg", "BG", "Bulgaria" },
                    { "e80a0960-2d8f-42ee-8825-4ea4011a3b5c", "flags/ch.svg", "CH", "Switzerland" },
                    { "e94e7176-aae3-49d6-92ba-88488979341b", "flags/ky.svg", "KY", "Cayman Islands" },
                    { "eae7c172-aa09-4ea8-b666-70a8a0982049", "flags/bn.svg", "BN", "Brunei Darussalam" },
                    { "eb5bc1db-cd36-4190-8b60-e54b5a96cf25", "flags/do.svg", "DO", "Dominican Republic" },
                    { "ec6d41f6-6200-4d89-b111-a72f4b7b5834", "flags/kz.svg", "KZ", "Kazakhstan" },
                    { "ed212ab1-e66a-4bab-9bc3-978b6d4421a8", "flags/us.svg", "US", "United States" },
                    { "edf660d9-019a-4b7d-82ed-f1f3b3f9b702", "flags/se.svg", "SE", "Sweden" },
                    { "ee3f8410-39da-4cb6-9fef-6a59a668e5c2", "flags/td.svg", "TD", "Chad" },
                    { "eedc29f7-2316-4d11-a0d0-611a9e810be5", "flags/gb.svg", "GB", "England" },
                    { "ef982284-dd18-40da-b63a-b9894670138e", "flags/sh.svg", "SH", "Saint Helena" },
                    { "f06c5a4b-d983-4aac-9c62-946817454a0a", "flags/km.svg", "KM", "Comoros" },
                    { "f092f589-513e-491b-b43d-10790de3b6b6", "flags/zm.svg", "ZM", "Zambia" },
                    { "f157fb56-788f-40d1-9735-7d3414607c5a", "flags/ai.svg", "AI", "Anguilla" },
                    { "f2656613-63b2-4c6d-a014-e60ec639e292", "flags/mz.svg", "MZ", "Mozambique" },
                    { "f2b4c73c-4a51-4fc5-9124-a0c9b1cf4390", "flags/cg.svg", "CG", "Congo" },
                    { "f6044a42-b2e6-4079-affa-a56138a70e1d", "flags/cr.svg", "CR", "Costa Rica" },
                    { "f664deee-5536-4bd7-ae6c-2b0c85a57916", "flags/dm.svg", "DM", "Dominica" },
                    { "f69e7201-1855-4ace-ae21-8a9be91bf0a3", "flags/es.svg", "ES", "Spain" },
                    { "f71d74d0-7f83-4783-b81c-7f348103888c", "flags/co.svg", "CO", "Colombia" },
                    { "f96639e0-0b84-4e3f-bc9a-68a758236015", "flags/jm.svg", "JM", "Jamaica" },
                    { "f9be1e0e-9d00-4110-a709-06ab4d7e41c4", "flags/ro.svg", "RO", "Romania" },
                    { "faca865f-1bde-4213-a9be-eb7625e61a97", "flags/id.svg", "ID", "Indonesia" },
                    { "fc8d8d96-6d8a-4958-8bdc-e92e57cfa87b", "flags/cm.svg", "CM", "Cameroon" },
                    { "fd5693ed-236f-4d66-ab85-650f694ba613", "flags/io.svg", "IO", "British Indian Ocean Territory" },
                    { "fe6556e2-a229-4888-8033-4b1e2d1402fb", "flags/lv.svg", "LV", "Latvia" },
                    { "fecd9d33-92e1-424c-9286-90dd7996b216", "flags/ua.svg", "UA", "Ukraine" },
                    { "ff548900-37f0-4b6e-9645-629c134f6612", "flags/ws.svg", "WS", "Samoa" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Managers_UserId",
                table: "Managers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "Managers");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

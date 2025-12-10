using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hattrick.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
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
                    { "0078015a-b706-460b-86a7-e6ee0e8523ab", "flags/sn.svg", "SN", "Senegal" },
                    { "01811d98-022f-44b5-b3db-e8a41f7f6154", "flags/ug.svg", "UG", "Uganda" },
                    { "01b8b41b-d683-459c-bd6e-223e4d0e5367", "flags/ro.svg", "RO", "Romania" },
                    { "01f6030f-f59c-4a06-9b07-266cb887fd7f", "flags/mt.svg", "MT", "Malta" },
                    { "03617351-0f0c-492c-a0bc-1ce6c0fe374e", "flags/ni.svg", "NI", "Nicaragua" },
                    { "03d6ae7f-8c1a-4d43-a8e8-f56856353d34", "flags/pf.svg", "PF", "French Polynesia" },
                    { "03f1b6cd-a211-4869-a436-861acdc5edaf", "flags/ky.svg", "KY", "Cayman Islands" },
                    { "03f1e20d-476d-4d7d-82fd-b12503c2a918", "flags/mu.svg", "MU", "Mauritius" },
                    { "04d4ab0b-aaa8-44f7-b929-e211a60e6e70", "flags/so.svg", "SO", "Somalia" },
                    { "050ee699-e55d-48c2-a1be-40bb60a924f8", "flags/se.svg", "SE", "Sweden" },
                    { "0622bde3-2225-4c76-af83-079e1ac47b5e", "flags/kp.svg", "KP", "North Korea" },
                    { "071a07ea-27c3-41fb-97e9-1c518a62981e", "flags/ly.svg", "LY", "Libya" },
                    { "07393d52-63a2-43a0-a781-a01db8989f13", "flags/ye.svg", "YE", "Yemen" },
                    { "079db9e8-aae3-4907-9ba7-969bd14437d4", "flags/uy.svg", "UY", "Uruguay" },
                    { "08355d0c-b051-44b3-881e-b9ad5a830889", "flags/to.svg", "TO", "Tonga" },
                    { "0863f59c-76fa-442d-914a-d86c943fe406", "flags/do.svg", "DO", "Dominican Republic" },
                    { "090dcaa8-adb2-46ba-a28c-5aa37ffe3c6c", "flags/gu.svg", "GU", "Guam" },
                    { "09589a81-be01-428d-9808-295c36cdd323", "flags/dk.svg", "DK", "Denmark" },
                    { "0afa96f8-c761-446b-bb08-76c6d295bfe6", "flags/ad.svg", "AD", "Andorra" },
                    { "0ddfa03d-5356-44c8-bcc5-cff5b9cb628c", "flags/es.svg", "ES", "Spain" },
                    { "0f2cdb16-8fa2-455a-8387-40a7e8722e12", "flags/pa.svg", "PA", "Panama" },
                    { "0f6ef7d7-94a7-4115-aba6-4fdb0ef5dc62", "flags/mw.svg", "MW", "Malawi" },
                    { "10b5b43a-d51c-447c-89ff-4e7aa1ac7d72", "flags/pk.svg", "PK", "Pakistan" },
                    { "10e578f3-2ad8-4c55-8fa9-1d6ad4ec5cfd", "flags/re.svg", "RE", "Réunion" },
                    { "1135eed6-a291-461e-9be9-b44863f84787", "flags/pg.svg", "PG", "Papua New Guinea" },
                    { "123aad34-eea2-4247-a2b5-98289616a35a", "flags/bg.svg", "BG", "Bulgaria" },
                    { "12905365-cb3d-48fe-8ab6-8f9df61762a8", "flags/dj.svg", "DJ", "Djibouti" },
                    { "1449c9e2-76bc-4a64-9a19-c2028d927c50", "flags/tt.svg", "TT", "Trinidad and Tobago" },
                    { "1748d047-f570-4ebd-a695-626277206a58", "flags/ba.svg", "BA", "Bosnia and Herzegovina" },
                    { "17a38e9e-fa9a-4b56-857d-00ca3859da65", "flags/pm.svg", "PM", "Saint Pierre and Miquelon" },
                    { "1be158ba-630e-445b-8410-1437bcac863d", "flags/bj.svg", "BJ", "Benin" },
                    { "1dfe518b-d27a-4959-bf75-73c617695bcb", "flags/bz.svg", "BZ", "Belize" },
                    { "1e8b58b3-b7f9-4a2c-ad86-2143c2707dd5", "flags/mr.svg", "MR", "Mauritania" },
                    { "1fc372f8-94a6-4af5-9360-bf1f2aa994be", "flags/im.svg", "IM", "Isle of Man" },
                    { "20468e3a-d061-4edd-a459-1f93f0a963c0", "flags/gb.svg", "GB", "Wales" },
                    { "20f914a9-7a7c-4779-893b-8045c5f03f7e", "flags/au.svg", "AU", "Australia" },
                    { "21956cb5-a25c-441d-ac6d-3ffd7e1efce0", "flags/lu.svg", "LU", "Luxembourg" },
                    { "220da3ce-52d4-414b-b95c-aa91bca7b044", "flags/co.svg", "CO", "Colombia" },
                    { "23176c0f-c3f9-442c-9c95-094d4f41a018", "flags/bt.svg", "BT", "Bhutan" },
                    { "2323527f-d4ff-49b4-b422-9340b0b7440d", "flags/bb.svg", "BB", "Barbados" },
                    { "2407be69-5799-4c8e-a246-6d25599e2c24", "flags/dz.svg", "DZ", "Algeria" },
                    { "25edbe4e-56f1-46ba-b41e-df33bb16ad6f", "flags/sk.svg", "SK", "Slovakia" },
                    { "267fc379-f176-488e-b27c-fc3470c97082", "flags/li.svg", "LI", "Liechtenstein" },
                    { "288af10c-651d-40d1-8cbd-2b96203e3cbe", "flags/bd.svg", "BD", "Bangladesh" },
                    { "2b6e1d4d-8403-4694-8ba1-3dbd4598f2c5", "flags/io.svg", "IO", "British Indian Ocean Territory" },
                    { "2b9869b9-dbe3-4840-bed7-bd8c301bbf29", "flags/mq.svg", "MQ", "Martinique" },
                    { "2ba5caf2-0174-4a43-8569-bfecde99b75f", "flags/je.svg", "JE", "Jersey" },
                    { "2f75b109-9212-4cad-a014-9ab29fb1f3a1", "flags/id.svg", "ID", "Indonesia" },
                    { "30de7568-1e6b-4f31-8caa-334a9c637583", "flags/tn.svg", "TN", "Tunisia" },
                    { "313ce961-da80-4e05-846a-23464d8523e6", "flags/gb.svg", "GB", "England" },
                    { "32d0dd37-eb65-4457-bf29-9baac326fa90", "flags/sj.svg", "SJ", "Svalbard and Jan Mayen" },
                    { "330dd25b-68e9-41b6-a304-a56ff8a862d7", "flags/tr.svg", "TR", "Turkey" },
                    { "33368b53-83ef-4018-87aa-cfe9af0de8fc", "flags/gb.svg", "GB", "United Kingdom" },
                    { "3353b936-47aa-467e-b488-743219a962e6", "flags/by.svg", "BY", "Belarus" },
                    { "33b18b8d-c436-47d5-8e8f-94628be8e327", "flags/mm.svg", "MM", "Myanmar" },
                    { "341b6616-b69f-47e5-a118-dc3676605852", "flags/jm.svg", "JM", "Jamaica" },
                    { "346c23cd-aadc-49b1-86fd-005b336ee8d9", "flags/aq.svg", "AQ", "Antarctica" },
                    { "3487a8ae-3095-4ceb-ac0a-482be1906b1b", "flags/az.svg", "AZ", "Azerbaijan" },
                    { "34b90eef-ef64-4ff1-89db-8483f0a69b78", "flags/vg.svg", "VG", "Virgin Islands (British)" },
                    { "352cb0bd-d8f8-4efd-8389-6d0f2624de7c", "flags/cx.svg", "CX", "Christmas Island" },
                    { "35581434-de42-45e2-ab28-1aa078f98356", "flags/rs.svg", "RS", "Serbia" },
                    { "35ffc3a9-80ef-46ec-a625-df27dcdafa8f", "flags/vc.svg", "VC", "Saint Vincent and the Grenadines" },
                    { "36067979-b300-4e79-a878-3dee2f1bfcf5", "flags/pr.svg", "PR", "Puerto Rico" },
                    { "3718d6ae-012d-4499-8360-f8c74a22d182", "flags/in.svg", "IN", "India" },
                    { "378f5994-9a4c-415a-928b-7d247b3b9f2d", "flags/ax.svg", "AX", "Åland Islands" },
                    { "37925ca9-df20-4931-ac28-ddeb0ca51cf7", "flags/et.svg", "ET", "Ethiopia" },
                    { "3962b735-318f-4085-b0e4-704522723985", "flags/bo.svg", "BO", "Bolivia" },
                    { "3a733f10-66af-47b0-a019-f9874e1427a5", "flags/is.svg", "IS", "Iceland" },
                    { "3bb56cf2-1048-4c7b-9f4b-73f52b0a0d1a", "flags/ke.svg", "KE", "Kenya" },
                    { "3cb17f06-6265-42de-afd2-83a70d49b02a", "flags/de.svg", "DE", "Germany" },
                    { "3cffc618-fe90-41df-add6-197fb58c2435", "flags/bm.svg", "BM", "Bermuda" },
                    { "3e350584-679b-490e-b967-0456977638f2", "flags/cd.svg", "CD", "Congo (Democratic Republic)" },
                    { "3fe9a8ec-412a-4e26-a79c-08c7781036f9", "flags/na.svg", "NA", "Namibia" },
                    { "414651fc-246c-4895-8867-c6f1207ad5ca", "flags/it.svg", "IT", "Italy" },
                    { "421d3ebe-ef90-4aa7-8d76-0e7d086e8058", "flags/ca.svg", "CA", "Canada" },
                    { "43343339-8de0-4772-b4d7-ee45193ca4e4", "flags/ng.svg", "NG", "Nigeria" },
                    { "4c69a2fb-2234-45d9-b63e-11ae020f7ace", "flags/sb.svg", "SB", "Solomon Islands" },
                    { "4f155e21-d3b9-435e-aca5-3696c5991530", "flags/hr.svg", "HR", "Croatia" },
                    { "5362c364-91a0-424d-a97f-0999c400e27e", "flags/eg.svg", "EG", "Egypt" },
                    { "5436dad6-f3f0-4572-bca9-71771a807430", "flags/ie.svg", "IE", "Ireland" },
                    { "556416a8-d4ef-4c4d-8229-e5930c0fb2ba", "flags/np.svg", "NP", "Nepal" },
                    { "593e667d-a35b-40f3-b2c0-9dd04ac01614", "flags/gs.svg", "GS", "South Georgia" },
                    { "59cb1f86-565f-4a8d-930b-e08369eba989", "flags/tz.svg", "TZ", "Tanzania" },
                    { "5a826413-2f8e-4eee-8bfa-8a8de1b85edc", "flags/kw.svg", "KW", "Kuwait" },
                    { "5a863084-2d76-4d9b-8255-0221245701ae", "flags/tk.svg", "TK", "Tokelau" },
                    { "5bcb7052-df75-42e6-a6b1-ea5aaba23a53", "flags/me.svg", "ME", "Montenegro" },
                    { "5be72c1a-d2a1-400c-af5b-3a4c25365608", "flags/lt.svg", "LT", "Lithuania" },
                    { "5c65e623-a6c3-48e2-8a7c-9b1d32417f73", "flags/tv.svg", "TV", "Tuvalu" },
                    { "5cc6ed6c-0880-421d-a226-4522b2b2acea", "flags/gi.svg", "GI", "Gibraltar" },
                    { "5df318af-bb49-4595-ba8f-5f05dd636643", "flags/ck.svg", "CK", "Cook Islands" },
                    { "5ea15896-4646-4e27-b398-0198cc3eac8f", "flags/ms.svg", "MS", "Montserrat" },
                    { "5f59d3e5-ad4f-4050-b5dc-b85b34607197", "flags/zw.svg", "ZW", "Zimbabwe" },
                    { "5fb11b8d-b9b5-42c7-adf6-78426ca1475a", "flags/mf.svg", "MF", "Saint Martin" },
                    { "5fb5c157-3f9e-4f7a-9baf-33cd22a0aa3a", "flags/eh.svg", "EH", "Western Sahara" },
                    { "629b1cac-757a-4755-b550-bdbaf6f39054", "flags/mz.svg", "MZ", "Mozambique" },
                    { "62edd6f3-6cf2-4141-8fbc-ade88896b066", "flags/ki.svg", "KI", "Kiribati" },
                    { "6508c0ed-91d0-4744-af15-4b85154f48b4", "flags/ru.svg", "RU", "Russia" },
                    { "65ff0902-2bff-4911-9ec1-8420871dcaa3", "flags/fm.svg", "FM", "Micronesia" },
                    { "666ed99b-0623-4856-ae66-a0cba3f5aaec", "flags/cg.svg", "CG", "Congo" },
                    { "682659a1-12a1-4749-bd62-d65a25f37904", "flags/gb.svg", "GB", "Scotland" },
                    { "6a2dc678-10ef-4fd6-bd3a-56c326c31236", "flags/ws.svg", "WS", "Samoa" },
                    { "6ad46c10-2623-4bae-b224-cf00b55663e7", "flags/mo.svg", "MO", "Macao" },
                    { "6ae56c9e-c229-4808-8506-fb7b47474870", "flags/cz.svg", "CZ", "Czech Republic" },
                    { "6b0bd177-9edd-4e36-8175-d8a3e8435174", "flags/al.svg", "AL", "Albania" },
                    { "6c4735cb-270d-44ee-9f37-0ec8fbfe5725", "flags/ir.svg", "IR", "Iran" },
                    { "6c9457d0-e2c3-4e82-9994-9409e55c5c65", "flags/cu.svg", "CU", "Cuba" },
                    { "6d944d01-6f13-489b-9ddd-053a738b4ec2", "flags/hu.svg", "HU", "Hungary" },
                    { "6e300be0-0543-4502-96e7-038d6e764bb7", "flags/ge.svg", "GE", "Georgia" },
                    { "6e70a31f-cf9b-4aa4-9ddf-443a50f6a061", "flags/cl.svg", "CL", "Chile" },
                    { "6ffb5004-70e7-4fd6-aafa-0738387f81c7", "flags/gw.svg", "GW", "Guinea-Bissau" },
                    { "71716ece-6a3f-4f49-940b-334510cf0d55", "flags/sh.svg", "SH", "Saint Helena" },
                    { "7581b1d5-457f-4f24-81e1-ffe39eb0de1d", "flags/tw.svg", "TW", "Taiwan" },
                    { "766fd862-1a54-48da-a2f6-5256465af58a", "flags/mv.svg", "MV", "Maldives" },
                    { "76de19fd-7bf1-4cc1-b4dc-7fd8d8bd1669", "flags/ve.svg", "VE", "Venezuela" },
                    { "7710a491-57e6-40d6-b78b-6719a8e0ea1d", "flags/nf.svg", "NF", "Norfolk Island" },
                    { "7718057d-2d49-4c12-abab-ac8c1da98f00", "flags/tg.svg", "TG", "Togo" },
                    { "7756906c-8726-46ab-999a-e1fbd562c515", "flags/ua.svg", "UA", "Ukraine" },
                    { "77ec91cc-68a3-474a-a0a2-21f6cdb90cc5", "flags/th.svg", "TH", "Thailand" },
                    { "7861dc9c-71c8-4689-be0e-0b1ad265ddeb", "flags/om.svg", "OM", "Oman" },
                    { "7c1e911c-0a93-4050-9563-7d32f454839b", "flags/vu.svg", "VU", "Vanuatu" },
                    { "7c577163-95ad-4c67-b0e2-db6861fa31f7", "flags/tc.svg", "TC", "Turks and Caicos Islands" },
                    { "7d1e7806-21b7-4e51-8cb6-737010bdb985", "flags/si.svg", "SI", "Slovenia" },
                    { "7d42b337-ce6f-4d8d-bb7f-3fb22f227bba", "flags/ma.svg", "MA", "Morocco" },
                    { "7e15e8ed-a39b-4e04-b16a-b990dabe8a03", "flags/ai.svg", "AI", "Anguilla" },
                    { "7ee6c9d5-7b34-40c7-836c-18ff00abc422", "flags/ls.svg", "LS", "Lesotho" },
                    { "7f156a58-4a75-4b36-84d7-ca595208888d", "flags/rw.svg", "RW", "Rwanda" },
                    { "802350f0-2689-4968-ae99-e68f0d54278c", "flags/sr.svg", "SR", "Suriname" },
                    { "80bb2031-6471-4c4a-8c98-f39fe2c2a035", "flags/pe.svg", "PE", "Peru" },
                    { "815ef8b4-4dae-4cbe-857d-1b18f737e9c6", "flags/lb.svg", "LB", "Lebanon" },
                    { "84560b0c-7be5-4c35-ba4a-9b463c976268", "flags/la.svg", "LA", "Lao People's Democratic Republic" },
                    { "84b27933-38d9-4fb6-8080-47c501fc80a9", "flags/wf.svg", "WF", "Wallis and Futuna" },
                    { "85d257f9-4a6e-46fd-bc84-38e15d0a227c", "flags/ar.svg", "AR", "Argentina" },
                    { "861d5ffb-12b2-4165-9ca7-e23ccf2b5fc2", "flags/as.svg", "AS", "American Samoa" },
                    { "86e96ae6-8d42-450a-a70c-e42efeeaa03d", "flags/tm.svg", "TM", "Turkmenistan" },
                    { "87bdb944-e339-48b7-8eb7-0e59935d1e6a", "flags/vi.svg", "VI", "Virgin Islands (U.S.)" },
                    { "8973de83-fb4f-4691-84ab-7ce5a91b3935", "flags/nl.svg", "NL", "Netherlands" },
                    { "8a952d69-c01e-4bf6-b8c2-62e97407615b", "flags/am.svg", "AM", "Armenia" },
                    { "8b7dad58-03f8-4a88-96cf-5831254d7f72", "flags/jo.svg", "JO", "Jordan" },
                    { "8c3c0e73-ac80-4625-96e0-844d872ec90b", "flags/sz.svg", "SZ", "Eswatini" },
                    { "8ce571b3-8052-424f-b228-1436eaa65dbb", "flags/fk.svg", "FK", "Falkland Islands" },
                    { "8d58d94a-934c-4b12-bd5a-e7d9b7e013d2", "flags/jp.svg", "JP", "Japan" },
                    { "8d6f0604-0ecf-4a5d-98a4-4a67bbfe9488", "flags/be.svg", "BE", "Belgium" },
                    { "8fb50962-7899-49fa-b181-dbaf1fb1347a", "flags/nz.svg", "NZ", "New Zealand" },
                    { "8fd5f745-ff96-4183-8239-539bf3ab10d8", "flags/mc.svg", "MC", "Monaco" },
                    { "908feb0c-d83a-4a7d-bafa-ea696aa583ae", "flags/br.svg", "BR", "Brazil" },
                    { "93f972d9-cb8c-4acc-b994-b721291fdc45", "flags/ss.svg", "SS", "South Sudan" },
                    { "94dee95f-4aa8-41eb-a88c-dd53a8b597ab", "flags/kz.svg", "KZ", "Kazakhstan" },
                    { "9541e331-650c-4d60-92f0-98bf443c2fd8", "flags/sv.svg", "SV", "El Salvador" },
                    { "9997f292-798a-4400-b1de-c4e7b777d6d3", "flags/ga.svg", "GA", "Gabon" },
                    { "9a00114a-3f16-41ec-ab10-3b7732ba2e55", "flags/bw.svg", "BW", "Botswana" },
                    { "9b51b132-a72c-48c0-b4d1-6e3805b98b17", "flags/bl.svg", "BL", "Saint Barthélemy" },
                    { "9b748f92-8801-4a67-9806-c2fb42cde494", "flags/gq.svg", "GQ", "Equatorial Guinea" },
                    { "9c5fafa8-a542-4c4b-9748-6f45420a29a0", "flags/hn.svg", "HN", "Honduras" },
                    { "9d56be8e-20be-4513-9cb4-af66e4ca2b00", "flags/cr.svg", "CR", "Costa Rica" },
                    { "9d8b5e92-720b-498e-a3f1-6ab015177dc8", "flags/no.svg", "NO", "Norway" },
                    { "9df63a13-286f-4e51-9ff2-708b20c8250e", "flags/il.svg", "IL", "Israel" },
                    { "a1e0ee30-6624-4f74-86c1-84578bee88d3", "flags/mk.svg", "MK", "North Macedonia" },
                    { "a2748d4c-a166-498c-92ab-d78f6783c40e", "flags/ne.svg", "NE", "Niger" },
                    { "a3d2d207-d4fc-4995-ae14-24076fdb7f9b", "flags/mh.svg", "MH", "Marshall Islands" },
                    { "a4629905-d2c7-4562-8266-543cda1e439d", "flags/ch.svg", "CH", "Switzerland" },
                    { "a48c9f38-6fae-480d-b033-b78d3bf02990", "flags/ps.svg", "PS", "Palestine" },
                    { "a4dbd32a-24d3-4f47-bd10-1cdce624e48b", "flags/nc.svg", "NC", "New Caledonia" },
                    { "a4e102a0-2297-4074-978e-f57a03c6aded", "flags/gm.svg", "GM", "Gambia" },
                    { "a588d372-1126-45df-81d6-cce95e40090c", "flags/bi.svg", "BI", "Burundi" },
                    { "abdf0e77-5394-4a00-a1ec-44dce83e9589", "flags/pw.svg", "PW", "Palau" },
                    { "acbc1c26-9125-4477-ab05-0980a06c6e9c", "flags/lk.svg", "LK", "Sri Lanka" },
                    { "af7f1a13-6cbd-49c6-97d3-e227f35623b3", "flags/er.svg", "ER", "Eritrea" },
                    { "afa52f85-8d90-4c8c-bac7-a9ed884fe857", "flags/sx.svg", "SX", "Sint Maarten" },
                    { "b01e18eb-cf11-4205-9335-df3354bf8882", "flags/py.svg", "PY", "Paraguay" },
                    { "b145d194-832f-4c51-9f43-141086bbd70a", "flags/bh.svg", "BH", "Bahrain" },
                    { "b309ac47-de67-496b-89ea-dcbd7d478082", "flags/sl.svg", "SL", "Sierra Leone" },
                    { "b451027d-68c8-4db3-9634-76bbde446b11", "flags/hk.svg", "HK", "Hong Kong" },
                    { "b4b9dadf-03d1-48cb-82ce-b337ab067f30", "flags/my.svg", "MY", "Malaysia" },
                    { "b56fe443-85d1-4785-b6b3-63517efe22c9", "flags/pl.svg", "PL", "Poland" },
                    { "b63f05b3-35a0-46e6-838d-a6d308238e97", "flags/gg.svg", "GG", "Guernsey" },
                    { "b6edda32-6a57-42ab-9b0e-975df1d0ba40", "flags/bf.svg", "BF", "Burkina Faso" },
                    { "b742e06a-ac97-400f-b8f3-576e54a4e5ee", "flags/ec.svg", "EC", "Ecuador" },
                    { "b8583c6e-ad93-4ba5-b2a8-78327bf6e85e", "flags/gp.svg", "GP", "Guadeloupe" },
                    { "b9718a76-c3b6-412f-865f-daa18215d189", "flags/af.svg", "AF", "Afghanistan" },
                    { "baf72f2f-c8c4-4963-b866-8fbee6004a38", "flags/tj.svg", "TJ", "Tajikistan" },
                    { "bb39ea92-9c16-4070-b55e-1c679a3db9c4", "flags/bs.svg", "BS", "Bahamas" },
                    { "bdb065f7-3202-4a59-a9ca-f046d2a3e964", "flags/ao.svg", "AO", "Angola" },
                    { "be30f257-de45-4682-9afd-e61f0d3f87bd", "flags/fo.svg", "FO", "Faroe Islands" },
                    { "bf03bd3b-1cb0-453f-b11e-c968f0b6b117", "flags/lc.svg", "LC", "Saint Lucia" },
                    { "bf932d06-0e1a-4017-bc5b-c3bab5ac5204", "flags/pn.svg", "PN", "Pitcairn" },
                    { "c05e3298-01f6-4164-a890-a42d5a79fab5", "flags/gb.svg", "GB", "Northern Ireland" },
                    { "c0c93faa-b659-4c6a-b064-0c8a87f9fbbc", "flags/ci.svg", "CI", "Côte d'Ivoire" },
                    { "c1354745-59ef-4f2a-8f87-4612a5ec1487", "flags/ht.svg", "HT", "Haiti" },
                    { "c3a69f81-2690-4e53-ba32-b3ccc831a441", "flags/mx.svg", "MX", "Mexico" },
                    { "c3aa36e1-cbe0-4730-852a-48bfbd6b371c", "flags/hm.svg", "HM", "Heard Island and McDonald Islands" },
                    { "c4031cbb-3b1f-4263-8e0d-fb803510827f", "flags/cf.svg", "CF", "Central African Republic" },
                    { "c4a515ea-2500-4548-a6a1-1eba428da3bb", "flags/fr.svg", "FR", "France" },
                    { "c8198c7b-71e0-416f-9907-dc4693b69de0", "flags/gt.svg", "GT", "Guatemala" },
                    { "c90af9c3-8885-4785-bc8d-bc31d48911bd", "flags/cm.svg", "CM", "Cameroon" },
                    { "c9e9b01a-6e85-42ae-aa1e-7c8904dbd3d4", "flags/gl.svg", "GL", "Greenland" },
                    { "ca4841d7-ee9a-40f5-8975-f74a7f908804", "flags/cw.svg", "CW", "Curaçao" },
                    { "cc07b7ad-4484-46cc-a996-a7e4169d72ec", "flags/ae.svg", "AE", "United Arab Emirates" },
                    { "cce615b7-004f-4185-9780-e1e86aa49916", "flags/cv.svg", "CV", "Cape Verde" },
                    { "cd5cbdc7-a21a-4ddc-8678-01945b9024e9", "flags/uz.svg", "UZ", "Uzbekistan" },
                    { "cd876967-9a0b-4541-93fe-2d666a6bf59e", "flags/fi.svg", "FI", "Finland" },
                    { "ce889b7c-ff05-4a28-8224-cd004841b8fc", "flags/za.svg", "ZA", "South Africa" },
                    { "ce9acc6e-500e-4950-aba7-ae00b2372839", "flags/ph.svg", "PH", "Philippines" },
                    { "cf626161-f3b8-4be2-950b-2c498f37fe81", "flags/tl.svg", "TL", "Timor-Leste" },
                    { "cf9efc86-661a-4430-b6b0-9e7381fafa4a", "flags/gy.svg", "GY", "Guyana" },
                    { "d10789cf-73be-4540-8116-8e66b36e2a72", "flags/gh.svg", "GH", "Ghana" },
                    { "d1d0b429-0840-4290-bf3a-1b78369ef264", "flags/sm.svg", "SM", "San Marino" },
                    { "d1e096d4-16a9-45e8-b966-0f40ca4f942a", "flags/at.svg", "AT", "Austria" },
                    { "d68ff333-15e7-4cb5-b12f-b2e1a5f9353d", "flags/vn.svg", "VN", "Vietnam" },
                    { "d69ea13e-eeea-4272-8e92-da527f0d5ea0", "flags/km.svg", "KM", "Comoros" },
                    { "d6b66ac9-242e-41ee-86f1-29b69f5fb8fb", "flags/zm.svg", "ZM", "Zambia" },
                    { "d6b82d5e-20b6-4835-8142-835b4c419314", "flags/lr.svg", "LR", "Liberia" },
                    { "d8ebd75c-0c02-49d9-b608-45d415a56885", "flags/ml.svg", "ML", "Mali" },
                    { "dc247a91-e8d1-4aaf-8385-fdf51690af62", "flags/lv.svg", "LV", "Latvia" },
                    { "dd31c3d0-772d-4d4f-b5e0-0a5df37941e2", "flags/cn.svg", "CN", "China" },
                    { "ddbe4264-8a9a-4e08-b75a-6499fd4d81d1", "flags/mg.svg", "MG", "Madagascar" },
                    { "de5226a7-adac-490a-a9b7-f760fbadb54b", "flags/sg.svg", "SG", "Singapore" },
                    { "df0076da-dbe8-4d37-b84d-0c8b326015fd", "flags/aw.svg", "AW", "Aruba" },
                    { "df2aafdd-d812-4aee-bd1c-d06001c32acb", "flags/td.svg", "TD", "Chad" },
                    { "df309302-8b6d-4821-bcd3-71fd6d4d5f54", "flags/st.svg", "ST", "Sao Tome and Principe" },
                    { "e03051f9-f812-4ec6-be14-32bea034d357", "flags/dm.svg", "DM", "Dominica" },
                    { "e2349c16-3439-443a-9a4f-8ac82b88da45", "flags/gf.svg", "GF", "French Guiana" },
                    { "e33c1120-815e-4c6b-b590-9d0109ae2aaa", "flags/yt.svg", "YT", "Mayotte" },
                    { "e3c73f7d-bf03-4f3b-975e-9f6ab8839557", "flags/kn.svg", "KN", "Saint Kitts and Nevis" },
                    { "e433aa6f-43f5-470c-9d0d-f72823adb91b", "flags/ee.svg", "EE", "Estonia" },
                    { "e4aa99c8-99e3-49e8-ade6-f0816fd758b2", "flags/kg.svg", "KG", "Kyrgyzstan" },
                    { "e5022058-d759-408e-8d31-0597893acaa1", "flags/bv.svg", "BV", "Bouvet Island" },
                    { "e6ca77e5-3283-467f-9f88-0b2cefc30ab2", "flags/ag.svg", "AG", "Antigua and Barbuda" },
                    { "e7cc8f02-f640-4ed5-81d0-9a57d6496648", "flags/nr.svg", "NR", "Nauru" },
                    { "e864ba8b-4960-4769-a678-a253374108e6", "flags/sc.svg", "SC", "Seychelles" },
                    { "ec7a7258-60d0-417e-8a43-478ae1ebb9cb", "flags/gn.svg", "GN", "Guinea" },
                    { "efc6e956-6c82-4431-98da-241b91beab09", "flags/fj.svg", "FJ", "Fiji" },
                    { "f01e8d29-cb61-40d9-bb2a-388e47e8086c", "flags/gr.svg", "GR", "Greece" },
                    { "f14ec4a8-16db-4bc3-8b3d-7ac10bcaa74b", "flags/bq.svg", "BQ", "Bonaire, Sint Eustatius and Saba" },
                    { "f170047f-1032-4954-9db3-d2118d0f111a", "flags/tf.svg", "TF", "French Southern Territories" },
                    { "f350cb40-f6c1-49a6-82ba-220e1182786b", "flags/qa.svg", "QA", "Qatar" },
                    { "f4686416-833b-4d19-afba-60afd0dcc816", "flags/md.svg", "MD", "Moldova" },
                    { "f51554c3-a228-4cef-84e2-259cd70dd7a3", "flags/va.svg", "VA", "Vatican City" },
                    { "f6a7218f-3801-4112-bb42-cea2499257ca", "flags/us.svg", "US", "United States" },
                    { "f797e37f-2834-482a-8833-d137c51f3ea6", "flags/cc.svg", "CC", "Cocos (Keeling) Islands" },
                    { "f7b3cb35-cbcd-4e86-a84f-4d4cdc4887ed", "flags/kr.svg", "KR", "South Korea" },
                    { "f7c88403-cab1-4a4c-9a59-67615daf8d13", "flags/kh.svg", "KH", "Cambodia" },
                    { "fb462818-71ac-4ac3-924d-47fc4fb4bac3", "flags/mn.svg", "MN", "Mongolia" },
                    { "fbf7eeca-b1bb-4b57-81da-c0ffec437b0c", "flags/nu.svg", "NU", "Niue" },
                    { "fd3e80c8-eb08-48d4-a557-f97d1ae0ba55", "flags/sd.svg", "SD", "Sudan" },
                    { "fdf39de2-1a97-4be0-ba68-9771d827e742", "flags/sa.svg", "SA", "Saudi Arabia" },
                    { "fe3c37d6-24b0-4679-b4b7-fb084e58172f", "flags/bn.svg", "BN", "Brunei Darussalam" },
                    { "fe993dc5-a437-4aef-bbe5-1beb44de53f9", "flags/iq.svg", "IQ", "Iraq" },
                    { "fef58a01-4a18-4c32-a46d-f9a9b8c33a35", "flags/pt.svg", "PT", "Portugal" },
                    { "fef60e75-6d2b-4974-9653-4c8e3cc6c778", "flags/cy.svg", "CY", "Cyprus" },
                    { "ff7abd10-2369-4f1f-987a-5f4c22ffdd1a", "flags/gd.svg", "GD", "Grenada" },
                    { "ffc91892-4a79-44c8-8c15-2704f2750c64", "flags/um.svg", "UM", "United States Minor Outlying Islands" }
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
